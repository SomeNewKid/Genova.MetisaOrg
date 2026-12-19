// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;

namespace Genova.MetisaOrg.Html;

/// <summary>
/// Identifies the current page or section in the header navigation.
/// </summary>
internal sealed class AriaCurrentNavModifier : IHtmlModifier
{
    private string _path = string.Empty;

    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        _path = executionContext.RequestContext.PathAndQuery.Split('?', 2)[0];
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        IElement? nav = document.QuerySelector("#header nav");
        if (nav is null || _path.Length == 0 ||
            nav.QuerySelector("a[aria-current='page'], a[aria-current='location']") is not null)
        {
            return;
        }

        // Keep the first matching section in reserve in case a later link matches exactly.
        IElement? section = null;
        foreach (IElement link in nav.QuerySelectorAll("a[href]"))
        {
            string? href = link.GetAttribute("href");
            if (string.IsNullOrEmpty(href))
            {
                continue;
            }

            if (_path.Equals(href, StringComparison.OrdinalIgnoreCase))
            {
                link.SetAttribute("aria-current", "page");
                return;
            }

            if (href != "/" && _path.StartsWith(href + "/", StringComparison.OrdinalIgnoreCase))
            {
                section ??= link;
            }
        }

        section?.SetAttribute("aria-current", "location");
    }
}
