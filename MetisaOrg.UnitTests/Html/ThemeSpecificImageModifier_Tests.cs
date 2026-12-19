// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Genova.MetisaOrg.Html;

namespace Genova.MetisaOrg.UnitTests.Html;

public class ThemeSpecificImageModifier_Tests
{
    [Fact]
    public void Modify_should_expand_a_marked_image_in_place()
    {
        using var document = new HtmlParser().ParseDocument("""
            <p>Before<img src="/-/images/workbench-{theme}.png" alt="The sandbox connects the agent to models.">After</p>
            """);

        new ThemeSpecificImageModifier().Modify(document);

        IElement picture = Assert.Single(document.QuerySelectorAll("p > picture.hero[data-theme-swap]"));
        Assert.Collection(
            picture.Children,
            source =>
            {
                Assert.Equal("source", source.LocalName);
                Assert.Equal("/-/images/workbench-dark.png", source.GetAttribute("srcset"));
                Assert.Equal("(prefers-color-scheme: dark)", source.GetAttribute("media"));
            },
            image =>
            {
                Assert.Equal("img", image.LocalName);
                Assert.Equal("/-/images/workbench-light.png", image.GetAttribute("src"));
                Assert.Equal("The sandbox connects the agent to models.", image.GetAttribute("alt"));
            });
        Assert.Equal("Before", picture.PreviousSibling?.TextContent);
        Assert.Equal("After", picture.NextSibling?.TextContent);
    }

    [Fact]
    public void Modify_should_preserve_every_other_image_attribute()
    {
        using var document = new HtmlParser().ParseDocument("""
            <img id="logo" src="logo-{theme}.jpg" alt="" width="300" height="120" loading="lazy" data-note="A &amp; B">
            """);
        var attributes = document.QuerySelector("img")!.Attributes
            .Where(attribute => attribute.Name != "src")
            .ToDictionary(attribute => attribute.Name, attribute => attribute.Value);

        new ThemeSpecificImageModifier().Modify(document);

        IElement image = Assert.Single(document.QuerySelectorAll("picture > img"));
        Assert.Equal("logo-light.jpg", image.GetAttribute("src"));
        foreach (var attribute in attributes)
        {
            Assert.Equal(attribute.Value, image.GetAttribute(attribute.Key));
        }
    }

    [Fact]
    public void Modify_should_leave_unmarked_and_missing_sources_unchanged()
    {
        using var document = new HtmlParser().ParseDocument("""
            <img src="plain.png" alt="{theme}"><img alt="Missing source">
            """);
        string original = document.Body!.InnerHtml;

        new ThemeSpecificImageModifier().Modify(document);

        Assert.Equal(original, document.Body.InnerHtml);
    }

    [Fact]
    public void Modify_should_leave_a_page_without_images_unchanged()
    {
        using var document = new HtmlParser().ParseDocument("<main>No images</main>");

        new ThemeSpecificImageModifier().Modify(document);

        Assert.Equal("<main>No images</main>", document.Body!.InnerHtml);
    }

    [Fact]
    public void Modify_should_expand_both_marked_images_in_order()
    {
        using var document = new HtmlParser().ParseDocument("""
            <img src="first-{theme}.png"><img src="second-{theme}.svg">
            """);

        new ThemeSpecificImageModifier().Modify(document);

        Assert.Collection(
            document.QuerySelectorAll("picture"),
            first =>
            {
                Assert.Equal("first-dark.png", first.QuerySelector("source")?.GetAttribute("srcset"));
                Assert.Equal("first-light.png", first.QuerySelector("img")?.GetAttribute("src"));
            },
            second =>
            {
                Assert.Equal("second-dark.svg", second.QuerySelector("source")?.GetAttribute("srcset"));
                Assert.Equal("second-light.svg", second.QuerySelector("img")?.GetAttribute("src"));
            });
    }
}
