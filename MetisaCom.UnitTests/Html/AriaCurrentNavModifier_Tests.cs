// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Genova.Common.Execution;
using Genova.Common.Websites;
using Genova.MetisaCom.Html;
using Moq;

namespace Genova.MetisaCom.UnitTests.Html;

public class AriaCurrentNavModifier_Tests
{
    private const string Html = """
        <header id="header">
          <div class="masthead">
            <div class="layout-container">
              <div class="site-title">
                <a href="/" class="naked" title="Metisa"><strong>Metisa</strong></a>
              </div>
            </div>
          </div>
          <nav>
            <div class="layout-container">
              <ul>
                <li><a href="/sandbox">Sandbox</a></li>
                <li><a href="/harness">Harness</a></li>
                <li><a href="/configuration">Configuration</a></li>
              </ul>
            </div>
          </nav>
        </header>
        <main><p>Explore the <a href="/sandbox">sandbox</a>.</p></main>
        <footer id="footer">
          <nav aria-label="Footer site links">
            <ul>
              <li><a href="/">Home</a></li>
              <li><a href="/notices">Notices</a></li>
              <li><a href="/sitemap">Sitemap</a></li>
            </ul>
          </nav>
        </footer>
        """;

    [Theory]
    [InlineData("/sandbox", "/sandbox")]
    [InlineData("/harness", "/harness")]
    [InlineData("/configuration", "/configuration")]
    [InlineData("/SANDBOX?essential", "/sandbox")]
    public void Modify_should_mark_only_the_current_page(string pathAndQuery, string href)
    {
        using var document = new HtmlParser().ParseDocument(Html);

        Modify(document, pathAndQuery);

        AssertCurrentLink(document, href, "page");
    }

    [Theory]
    [InlineData("/sandbox/networks", "/sandbox")]
    [InlineData("/HARNESS/tools/example?essential", "/harness")]
    public void Modify_should_mark_the_parent_section_of_a_nested_page(string pathAndQuery, string href)
    {
        using var document = new HtmlParser().ParseDocument(Html);

        Modify(document, pathAndQuery);

        AssertCurrentLink(document, href, "location");
    }

    [Theory]
    [InlineData("")]
    [InlineData("/")]
    [InlineData("/notices")]
    [InlineData("/sitemap")]
    [InlineData("/sandboxing")]
    [InlineData("/other?next=/harness")]
    public void Modify_should_leave_unmatched_pages_unmarked(string pathAndQuery)
    {
        using var document = new HtmlParser().ParseDocument(Html);

        Modify(document, pathAndQuery);

        Assert.Empty(document.QuerySelectorAll("[aria-current]"));
    }

    [Theory]
    [InlineData("page")]
    [InlineData("location")]
    public void Modify_should_preserve_an_existing_current_link(string value)
    {
        using var document = new HtmlParser().ParseDocument(Html);
        document.QuerySelector("#header nav a[href='/harness']")!.SetAttribute("aria-current", value);

        Modify(document, "/sandbox");

        AssertCurrentLink(document, "/harness", value);
    }

    [Fact]
    public void Modify_should_prefer_an_exact_match_over_an_earlier_parent_link()
    {
        using var document = new HtmlParser().ParseDocument(Html);
        document.QuerySelector("#header nav a[href='/configuration']")!.SetAttribute("href", "/sandbox/configuration");

        Modify(document, "/sandbox/configuration");

        AssertCurrentLink(document, "/sandbox/configuration", "page");
    }

    [Fact]
    public void Modify_should_ignore_navigation_outside_the_identified_header()
    {
        using var document = new HtmlParser().ParseDocument(Html);
        document.QuerySelector("header")!.RemoveAttribute("id");

        Modify(document, "/sandbox");

        Assert.Empty(document.QuerySelectorAll("[aria-current]"));
    }

    [Fact]
    public void Modify_should_allow_a_header_without_navigation()
    {
        using var document = new HtmlParser().ParseDocument(Html);
        document.QuerySelector("#header nav")!.Remove();

        Modify(document, "/");

        Assert.Empty(document.QuerySelectorAll("[aria-current]"));
    }

    private static void Modify(IDocument document, string pathAndQuery)
    {
        Mock<IExecutionContext> context = new();
        context.Setup(c => c.RequestContext.PathAndQuery).Returns(pathAndQuery);
        AriaCurrentNavModifier modifier = new();
        modifier.Initialize(context.Object, Mock.Of<IWebsite>());
        modifier.Modify(document);
    }

    private static void AssertCurrentLink(IDocument document, string href, string value)
    {
        IElement current = Assert.Single(document.QuerySelectorAll("[aria-current]"));
        Assert.Same(document.QuerySelector($"#header nav a[href='{href}']"), current);
        Assert.Equal(value, current.GetAttribute("aria-current"));
    }
}
