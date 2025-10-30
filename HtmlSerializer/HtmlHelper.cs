using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    public class HtmlHelper
    {
        public static HtmlHelper Instance => _instance;

        private static readonly HtmlHelper _instance = new HtmlHelper();
        public string[] AllTags { get; private set; }
        public string[] SelfClosingTags { get; private set; }
        private HtmlHelper()
        {
            var allTagsJson = File.ReadAllText("seed/HtmlTags.json");
            AllTags = JsonSerializer.Deserialize<string[]>(allTagsJson);
            var selfClosingJson = File.ReadAllText("seed/HtmlVoidTags.json");
            SelfClosingTags = JsonSerializer.Deserialize<string[]>(selfClosingJson);
        }
    }
}
