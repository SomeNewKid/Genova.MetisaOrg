// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;
using Genova.MetisaCom.Utilities;

namespace Genova.MetisaCom.Html;

/// <summary>
/// Expands image source paths containing {theme} into light and dark picture sources.
/// </summary>
internal sealed class ThemeSpecificImageModifier : IHtmlModifier
{
    private const string ThemeMarker = "{theme}";

    private bool _hasEssentialQuery = false;

    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        string pathAndQuery = executionContext.RequestContext.PathAndQuery;
        string[] splits = pathAndQuery.Split('?');
        string path = splits[0];
        string query = splits.Length > 1 ? splits[1] : "";
        if (!string.IsNullOrEmpty(query))
        {
            _hasEssentialQuery = PageRenderer.HasEssentialQuery(query);
        }
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        foreach (IElement image in document.QuerySelectorAll("img[src]"))
        {
            string? src = image.GetAttribute("src");
            if (src is null || !src.Contains(ThemeMarker, StringComparison.Ordinal))
            {
                continue;
            }

            IElement picture = document.CreateElement("picture");
            picture.SetAttribute("class", "hero");
            picture.SetAttribute("data-theme-swap", string.Empty);

            if (!_hasEssentialQuery)
            {
                IElement source = document.CreateElement("source");
                source.SetAttribute("srcset", src.Replace(ThemeMarker, "dark", StringComparison.Ordinal));
                source.SetAttribute("media", "(prefers-color-scheme: dark)");
                picture.AppendChild(source);
            }

            // Reuse the original image to retain its attributes and position in the document.
            image.Parent!.ReplaceChild(picture, image);
            image.SetAttribute("src", src.Replace(ThemeMarker, "light", StringComparison.Ordinal));
            picture.AppendChild(image);
        }
    }
}
