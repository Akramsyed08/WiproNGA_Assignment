using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WiproNGA_Assignment.Helpers
{
    public static class HtmlHelpers
    {
        public static IHtmlContent StyledTextBox(
            this IHtmlHelper html,
            string name,
            string placeholder)
        {
            return new HtmlString(
                $"<input name='{name}' placeholder='{placeholder}' class='form-control' />"
            );
        }
    }
}