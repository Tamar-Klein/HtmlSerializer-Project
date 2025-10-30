using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HtmlSerializer
{
    public static class HtmlElementExtensions
    {
        // הפונקציה הראשית שמחזירה רשימה של HtmlElement שעונים ל-selector
        public static List<HtmlElement> Find(this HtmlElement element, Selector selector)
        {
            var results = new HashSet<HtmlElement>(); // HashSet מונע כפילויות
            FindRecursive(element, selector, results);
            return results.ToList(); // מחזיר רשימה
        }

        // פונקציה רקורסיבית שמחפשת את האלמנטים
        private static void FindRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            // לולאה על כל הצאצאים של האלמנט הנוכחי
            foreach (var descendant in element.Descendants())
            {
                if (Matches(descendant, selector))
                {
                    results.Add(descendant); // מונע כפילויות
                }
            }

            // אם יש Child ב-selector, מריצים רקורסיה על הרשימה המסוננת
            if (selector.Child != null)
            {
                foreach (var matched in results.ToList()) // HashSet לא ניתן לשינוי תוך כדי לולאה
                {
                    FindRecursive(matched, selector.Child, results);
                }
            }
        }

        // פונקציה שמבצעת בדיקה אם אלמנט מסוים מתאים ל-selector
        private static bool Matches(HtmlElement element, Selector selector)
        {
            if (!string.IsNullOrEmpty(selector.TagName) && element.Name != selector.TagName)
                return false;
            if (!string.IsNullOrEmpty(selector.Id) && element.Id != selector.Id)
                return false;
            if (selector.Classes != null && selector.Classes.Any())
            {
                foreach (var cls in selector.Classes)
                {
                    if (!element.Classes.Contains(cls))
                        return false;
                }
            }
            return true;
        }
    }
}
