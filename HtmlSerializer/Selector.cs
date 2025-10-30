using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    public class Selector
    {
        public string TagName { get; set; } = "";
        public string Id { get; set; } = "";
        public List<string> Classes { get; set; } = new List<string>();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        // ממיר מחרוזת CSS selector לאובייקט Selector
        public static Selector Parse(string query)
        {
            var validHtmlTags = HtmlHelper.Instance.AllTags;

            var levels = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector root = null;
            Selector current = null;

            foreach (var level in levels)
            {
                string tagName = "";
                string id = "";
                List<string> classes = new List<string>();

                string[] parts = level.Split(new char[] { '#', '.' }, StringSplitOptions.None);
                int index = 0;

                if (!string.IsNullOrEmpty(parts[0]) && validHtmlTags.Contains(parts[0]))
                {
                    tagName = parts[0];
                    index = 1;
                }
                else if (string.IsNullOrEmpty(parts[0]))
                {
                    index = 1;
                }

                int pos = 0;
                for (; pos < level.Length; pos++)
                {
                    if (level[pos] == '#')
                    {
                        id = parts[index];
                        index++;
                    }
                    else if (level[pos] == '.')
                    {
                        classes.Add(parts[index]);
                        index++;
                    }
                }

                var sel = new Selector
                {
                    TagName = tagName,
                    Id = id,
                    Classes = classes
                };

                if (root == null)
                {
                    root = sel;
                    current = sel;
                }
                else
                {
                    sel.Parent = current;
                    current.Child = sel;
                    current = sel;
                }
            }

            return root;
        }
    }

}

