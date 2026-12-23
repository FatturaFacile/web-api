// <copyright file="PrintSvgFeaturesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.PrintDesigner;
using Xunit;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>Dashes, gradients, clip paths, masks, style sheets and text of SVG logos; the drawings are 100 units wide, 10 pixels each.</summary>
public sealed class PrintSvgFeaturesTests
{
    [Fact]
    public void Dashes_LeaveGaps_AndTheOffsetMovesThem()
    {
        var image = Draw("<path d=\"M0 20 H100\" stroke=\"black\" stroke-width=\"10\" stroke-dasharray=\"20 20\"/>"
            + "<path d=\"M0 50 H100\" stroke=\"black\" stroke-width=\"10\" stroke-dasharray=\"20\" stroke-dashoffset=\"20\"/>"
            + "<path d=\"M0 80 H100\" stroke=\"black\" stroke-width=\"10\" stroke-dasharray=\"0 25\" stroke-linecap=\"round\"/>");

        Assert.Equal(255, Alpha(image, 100, 200));
        Assert.Equal(0, Alpha(image, 300, 200));
        Assert.Equal(255, Alpha(image, 500, 200));
        Assert.Equal(0, Alpha(image, 100, 500));
        Assert.Equal(255, Alpha(image, 300, 500));
        Assert.Equal(255, Alpha(image, 250, 800));
        Assert.Equal(0, Alpha(image, 125, 800));
    }

    [Theory]
    [InlineData("stroke-dasharray=\"0 0\"")]
    [InlineData("stroke-dasharray=\"-1 4\"")]
    [InlineData("stroke-dasharray=\"0.001 0.001\"")]
    [InlineData("stroke-dasharray=\"none\"")]
    public void Dashes_ThatCannotBeUsedLeaveASolidLine(string dashes)
    {
        var image = Draw($"<path d=\"M0 50 H100\" stroke=\"black\" stroke-width=\"10\" {dashes}/>");

        Assert.Equal(255, Alpha(image, 300, 500));
    }

    [Fact]
    public void LinearGradients_UseEveryStop_UnitsSpreadAndInheritance()
    {
        var image = Draw("<linearGradient id=\"base\"><stop offset=\"0\" stop-color=\"red\"/><stop offset=\"50%\" stop-color=\"#00ff00\"/><stop offset=\"1\" style=\"stop-color:blue;stop-opacity:0.5\"/></linearGradient>"
            + "<linearGradient id=\"user\" href=\"#base\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"20\" spreadMethod=\"repeat\"/>"
            + "<linearGradient id=\"mirror\" href=\"#user\" spreadMethod=\"reflect\"/>"
            + "<rect width=\"100\" height=\"20\" fill=\"url(#base)\"/>"
            + "<rect y=\"30\" width=\"100\" height=\"20\" fill=\"url(#user)\"/>"
            + "<rect y=\"60\" width=\"100\" height=\"20\" fill=\"url(#mirror)\"/>");

        Assert.True(Red(image, 5, 100) > 245);
        Assert.True(Green(image, 500, 100) > 245);
        Assert.InRange(Alpha(image, 995, 100), 126, 132);
        Assert.True(Red(image, 205, 400) > 230);
        Assert.True(Green(image, 100, 400) > 240);
        Assert.True(Red(image, 395, 700) > 240);
        Assert.True(Red(image, 205, 700) < 10);
    }

    [Fact]
    public void RadialGradients_GoFromTheFocalPointToTheCircle()
    {
        var image = Draw("<radialGradient id=\"r\"><stop offset=\"0\" stop-color=\"red\"/><stop offset=\"1\" stop-color=\"blue\"/></radialGradient>"
            + "<radialGradient id=\"f\" href=\"#r\" fx=\"5%\" fy=\"50%\" gradientTransform=\"translate(0 0)\"/>"
            + "<rect width=\"50\" height=\"50\" fill=\"url(#r)\"/>"
            + "<rect x=\"50\" y=\"50\" width=\"50\" height=\"50\" fill=\"url(#f)\"/>");

        Assert.True(Red(image, 250, 250) > 240);
        Assert.True(Red(image, 5, 5) < 10);
        Assert.True(Red(image, 990, 750) < 20);
    }

    [Fact]
    public void Gradients_WithoutStopsOrSizeOrInverseAreNotPainted()
    {
        var image = Draw("<linearGradient id=\"empty\"/>"
            + "<linearGradient id=\"g\"><stop offset=\"0\" stop-color=\"red\"/></linearGradient>"
            + "<linearGradient id=\"flat\" href=\"#g\" gradientTransform=\"scale(0)\"/>"
            + "<rect width=\"20\" height=\"20\" fill=\"url(#empty)\"/>"
            + "<line x1=\"0\" y1=\"50\" x2=\"100\" y2=\"50\" stroke=\"url(#g)\" stroke-width=\"10\"/>"
            + "<rect y=\"70\" width=\"20\" height=\"20\" fill=\"url(#flat)\"/>"
            + "<rect x=\"70\" y=\"70\" width=\"20\" height=\"20\" fill=\"url(#g)\"/>");

        Assert.Equal(0, Alpha(image, 100, 100));
        Assert.Equal(0, Alpha(image, 500, 500));
        Assert.Equal(0, Alpha(image, 100, 800));
        Assert.Equal(255, Red(image, 800, 800));
    }

    [Fact]
    public void ClipPaths_RestrictShapesAndGroups_InBothUnits()
    {
        var image = Draw("<clipPath id=\"half\"><rect width=\"50\" height=\"100\"/></clipPath>"
            + "<clipPath id=\"box\" clipPathUnits=\"objectBoundingBox\"><rect width=\"1\" height=\"0.5\"/></clipPath>"
            + "<g clip-path=\"url(#half)\"><rect width=\"100\" height=\"20\"/></g>"
            + "<rect y=\"40\" width=\"100\" height=\"40\" clip-path=\"url(#box)\"/>"
            + "<rect y=\"90\" width=\"100\" height=\"10\" clip-path=\"url(#missing)\"/>");

        Assert.Equal(255, Alpha(image, 250, 100));
        Assert.Equal(0, Alpha(image, 750, 100));
        Assert.Equal(255, Alpha(image, 750, 500));
        Assert.Equal(0, Alpha(image, 750, 700));
        Assert.Equal(255, Alpha(image, 750, 950));
    }

    [Fact]
    public void Masks_ScaleTheOpacityByLuminanceOrAlpha_AndASelfReferenceEnds()
    {
        var image = Draw("<mask id=\"gray\"><rect width=\"100\" height=\"100\" fill=\"#808080\"/></mask>"
            + "<mask id=\"alpha\" mask-type=\"alpha\" maskContentUnits=\"objectBoundingBox\"><rect width=\"0.5\" height=\"1\"/></mask>"
            + "<mask id=\"self\"><rect width=\"100\" height=\"100\" fill=\"white\" mask=\"url(#self)\"/></mask>"
            + "<rect width=\"100\" height=\"20\" mask=\"url(#gray)\"/>"
            + "<rect y=\"40\" width=\"100\" height=\"20\" mask=\"url(#alpha)\"/>"
            + "<rect y=\"80\" width=\"100\" height=\"20\" mask=\"url(#self)\"/>");

        Assert.InRange(Alpha(image, 500, 100), 126, 130);
        Assert.Equal(255, Alpha(image, 250, 500));
        Assert.Equal(0, Alpha(image, 750, 500));
    }

    [Fact]
    public void StyleSheets_ApplyByTypeClassIdAndAncestors_InOrderOfSpecificity()
    {
        var image = Draw("<style><![CDATA[ /* brand */ @media print { rect { fill: black } } @import url(x.css); rect { fill: red } .blue { fill: blue !important } #own { fill: #00ff00 }"
            + " g > .deep { fill: blue } svg g rect.far, circle:hover { fill: blue } ]]></style>"
            + "<rect width=\"10\" height=\"10\"/>"
            + "<rect x=\"20\" width=\"10\" height=\"10\" class=\"other blue\" fill=\"black\"/>"
            + "<rect x=\"40\" width=\"10\" height=\"10\" id=\"own\" class=\"blue\"/>"
            + "<rect x=\"60\" width=\"10\" height=\"10\" class=\"blue\" style=\"fill: red\"/>"
            + "<g><rect y=\"20\" width=\"10\" height=\"10\" class=\"deep\"/><g><rect x=\"20\" y=\"20\" width=\"10\" height=\"10\" class=\"far\"/></g></g>"
            + "<rect x=\"40\" y=\"20\" width=\"10\" height=\"10\" class=\"deep far\"/>");

        Assert.Equal(255, Red(image, 50, 50));
        Assert.Equal(255, Blue(image, 250, 50));
        Assert.Equal(255, Green(image, 450, 50));
        Assert.Equal(255, Red(image, 650, 50));
        Assert.Equal(255, Blue(image, 50, 250));
        Assert.Equal(255, Blue(image, 250, 250));
        Assert.Equal(255, Red(image, 450, 250));
    }

    [Fact]
    public void Text_IsDrawnWithTheStrokeFont_AndAlignedByItsAnchor()
    {
        var start = Draw("<text x=\"50\" y=\"60\" font-size=\"30\">II</text>");
        var end = Draw("<text x=\"50\" y=\"60\" font-size=\"30\" text-anchor=\"end\">II</text>");
        var middle = Draw("<g text-anchor=\"middle\"><text x=\"50\" y=\"60\" font-size=\"30\" font-weight=\"700\">II</text></g>");

        Assert.True(Ink(start, 500, 1000) > 0);
        Assert.Equal(0, Ink(start, 0, 480));
        Assert.True(Ink(end, 0, 500) > 0);
        Assert.Equal(0, Ink(end, 520, 1000));
        Assert.True(Ink(middle, 0, 500) > 0 && Ink(middle, 500, 1000) > 0);
    }

    [Fact]
    public void Text_TspansMoveAndRepaint_AndEveryGlyphIsDrawn()
    {
        const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,:;-_+=/\\'&quot;!?()*#%&amp;@&lt;&gt;ß€ÀÉÊÑÜÇ";
        var image = Draw($"<text x=\"0\" y=\"10\" font-size=\"3\">{Characters}</text>"
            + "<text x=\"0\" y=\"50\" font-size=\"20\">A <tspan fill=\"red\" dx=\"5\" dy=\"10\">B</tspan><tspan x=\"0\" y=\"90\" display=\"none\">C</tspan></text>"
            + "<text x=\"90\" y=\"90\" font-size=\"20\" fill=\"none\">D</text>"
            + "<text x=\"70\" y=\"50\" font-size=\"20\">\u4e2d</text>"
            + "<text y=\"99\">   </text>");

        Assert.True(Ink(image, 0, 1000) > 0);
        Assert.Contains(Enumerable.Range(0, image.Width * image.Height), pixel => image.Alpha.Span[pixel] == 255 && image.Data.Span[pixel * 3] == 255);
        Assert.Equal(0, Alpha(image, 950, 850));
    }

    [Fact]
    public void Text_CanClipAndFillWithAGradient()
    {
        var image = Draw("<linearGradient id=\"g\"><stop offset=\"0\" stop-color=\"red\"/><stop offset=\"1\" stop-color=\"blue\"/></linearGradient>"
            + "<clipPath id=\"t\"><text x=\"10\" y=\"40\" font-size=\"40\">H</text></clipPath>"
            + "<rect width=\"100\" height=\"50\" clip-path=\"url(#t)\"/>"
            + "<text x=\"10\" y=\"90\" font-size=\"40\" fill=\"url(#g)\">HH</text>");

        Assert.Equal(0, Alpha(image, 900, 250));
        Assert.True(Ink(image, 0, 400) > 0);
    }

    private static PrintDecodedImage Draw(string content)
    {
        var image = PrintImageDecoder.Decode(Encoding.UTF8.GetBytes($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 100 100\">{content}</svg>"));
        Assert.NotNull(image);
        return image;
    }

    private static int Alpha(PrintDecodedImage image, int x, int y) => image.Alpha.Span[(y * image.Width) + x];

    private static int Red(PrintDecodedImage image, int x, int y) => image.Data.Span[((y * image.Width) + x) * 3];

    private static int Green(PrintDecodedImage image, int x, int y) => image.Data.Span[(((y * image.Width) + x) * 3) + 1];

    private static int Blue(PrintDecodedImage image, int x, int y) => image.Data.Span[(((y * image.Width) + x) * 3) + 2];

    private static int Ink(PrintDecodedImage image, int left, int right) =>
        Enumerable.Range(0, image.Height).Sum(y => Enumerable.Range(left, right - left).Count(x => Alpha(image, x, y) > 0));
}
