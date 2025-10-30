using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    public class HtmlElement
    {
        public string Name { get; set; } = "";
        public string Id { get; set; } = "";
        public List<string> Classes { get; set; } = new List<string>();
        public List<string> Attributes { get; set; } = new List<string>();
        public string InnerHtml { get; set; } = "";
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; } = new List<HtmlElement>();

        // הפונקציה רצה על כל העץ מהאלמנט הזה ומטה
        public IEnumerable<HtmlElement> Descendants()
        {
            var queue = new Queue<HtmlElement>();
            queue.Enqueue(this);
            var seen = new HashSet<HtmlElement>();

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (!seen.Add(current)) continue; // מונע כפילויות
                yield return current;

                foreach (var child in current.Children)
                    queue.Enqueue(child);
            }
        }

        // הפונקציה רצה על כל העץ מהאלמנט הזה ומעלה
        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }
    }

}
