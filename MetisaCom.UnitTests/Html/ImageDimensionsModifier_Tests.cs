// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Html.Parser;
using Genova.MetisaCom.Html;

namespace Genova.MetisaCom.UnitTests.Html;

public class ImageDimensionsModifier_Tests
{
    [Fact]
    public void Modify_should_apply_dimensions_to_each_image_and_preserve_other_attributes()
    {
        using var document = new HtmlParser().ParseDocument("""
            <img src="first.png?v=2#300x120" id="first" alt="First" loading="lazy">
            <img src="second.jpg#1x2">
            """);

        new ImageDimensionsModifier().Modify(document);

        Assert.Collection(
            document.QuerySelectorAll("img"),
            first =>
            {
                Assert.Equal("first.png?v=2", first.GetAttribute("src"));
                Assert.Equal("300", first.GetAttribute("width"));
                Assert.Equal("120", first.GetAttribute("height"));
                Assert.Equal("first", first.Id);
                Assert.Equal("First", first.GetAttribute("alt"));
                Assert.Equal("lazy", first.GetAttribute("loading"));
            },
            second =>
            {
                Assert.Equal("second.jpg", second.GetAttribute("src"));
                Assert.Equal("1", second.GetAttribute("width"));
                Assert.Equal("2", second.GetAttribute("height"));
            });
    }

    [Fact]
    public void Modify_should_leave_unrelated_and_invalid_fragments_unchanged()
    {
        using var document = new HtmlParser().ParseDocument("""
            <img><img src="plain.png"><img src="icons.svg#logo"><img src="a#0x12">
            <img src="a#12x0"><img src="a#-1x2"><img src="a#12x"><img src="a#12x3px">
            <img src="a#999999999999x2"><img src="a#icon#12x3"><img src="a#12x 3">
            """);
        string original = document.Body!.InnerHtml;

        new ImageDimensionsModifier().Modify(document);

        Assert.Equal(original, document.Body.InnerHtml);
    }

    [Fact]
    public void Modify_should_leave_a_page_without_images_unchanged()
    {
        using var document = new HtmlParser().ParseDocument("<p>No images</p>");

        new ImageDimensionsModifier().Modify(document);

        Assert.Equal("<p>No images</p>", document.Body!.InnerHtml);
    }

    [Fact]
    public void Modify_should_remove_dimensions_before_theme_expansion()
    {
        using var document = new HtmlParser().ParseDocument("""
            <img src="/-/images/workbench-{theme}.png#1448x1086" alt="Workbench">
            """);

        new ImageDimensionsModifier().Modify(document);
        new ThemeSpecificImageModifier().Modify(document);

        var picture = Assert.Single(document.QuerySelectorAll("picture[data-theme-swap]"));
        Assert.Equal("/-/images/workbench-dark.png", picture.QuerySelector("source")?.GetAttribute("srcset"));
        var image = Assert.Single(picture.QuerySelectorAll("img"));
        Assert.Equal("/-/images/workbench-light.png", image.GetAttribute("src"));
        Assert.Equal("1448", image.GetAttribute("width"));
        Assert.Equal("1086", image.GetAttribute("height"));
        Assert.Equal("Workbench", image.GetAttribute("alt"));
    }
}
