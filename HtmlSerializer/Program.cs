using HtmlSerializer;
using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string url = "https://forum.netfree.link:20907";
        var html = await Load(url);
        var tagMatches = Regex.Matches(html, @"<[^>]+>|[^<]+");
        HtmlElement root = new HtmlElement { Name = "root",Children = new List<HtmlElement>(),Attributes = new List<string>(), Classes = new List<string>() };
        HtmlElement current = root;
        var allTags = HtmlHelper.Instance.AllTags;
        var selfClosingTags = HtmlHelper.Instance.SelfClosingTags;
        foreach (Match match in tagMatches)
        {
            string token = match.Value.Trim();
            if (string.IsNullOrEmpty(token)) continue;
            if (!token.StartsWith("<"))
            {
                current.InnerHtml += (string.IsNullOrEmpty(current.InnerHtml) ? "" : " ") + token;
                continue;
            }
            if (token.StartsWith("</"))
            {
                if (current.Parent != null)
                    current = current.Parent;
                continue;
            }
            var tagNameMatch = Regex.Match(token, @"^<(\w+)");
            if (!tagNameMatch.Success) continue;
            string tagName = tagNameMatch.Groups[1].Value;
            var newElement = new HtmlElement{ Name = tagName,Children = new List<HtmlElement>(),Attributes = new List<string>(),Classes = new List<string>(),Parent = current};
            var attrMatches = Regex.Matches(token, @"(\w+)=([""'])(.*?)\2");
            foreach (Match m in attrMatches)
            {
                string attrName = m.Groups[1].Value;
                string attrValue = m.Groups[3].Value;
                newElement.Attributes.Add($"{attrName}=\"{attrValue}\"");
                if (attrName == "id")
                    newElement.Id = attrValue;
                else if (attrName == "class")
                    newElement.Classes.AddRange(attrValue.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            }
            bool selfClosing = token.EndsWith("/>") || selfClosingTags.Contains(tagName);
            current.Children.Add(newElement);
            if (!selfClosing)
                current = newElement;
        }
        //var selector = Selector.Parse("li.nav-item a span");
        //var results = root.Find(selector);
        //foreach (var el in results)
        //    Console.WriteLine($"{el.Name} #{el.Id} .{string.Join(" ", el.Classes)}");
    }
    static async Task<string> Load(string url)
    {
        using HttpClient client = new HttpClient();
        var response = await client.GetAsync(url);
        return await response.Content.ReadAsStringAsync();
    }
    //static void PrintTree(HtmlElement node, int indent = 0)
    //{
    //    Console.WriteLine($"{new string(' ', indent)}<{node.Name} id='{node.Id}' class='{string.Join(" ", node.Classes)}'> InnerHtml: {node.InnerHtml}");
    //    foreach (var child in node.Children)
    //        PrintTree(child, indent + 2);
    //}

}

