using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Text;

namespace WiproNGA_Assignment.TagHelpers
{
    [HtmlTargetElement("rating-stars")]
    public class RatingStarsTagHelper : TagHelper
    {
        public int Count { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";

            var sb = new StringBuilder();

            for (int i = 0; i < Count; i++)
                sb.Append("⭐");

            output.Content.SetHtmlContent(sb.ToString());
        }
    }
}