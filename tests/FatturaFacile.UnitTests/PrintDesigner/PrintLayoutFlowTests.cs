// <copyright file="PrintLayoutFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;
using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The carried-forward rows of a table that continues on another page, and the blocks that flow after the table.</summary>
public sealed class PrintLayoutFlowTests
{
    private static readonly Dictionary<string, string> Values = new(StringComparer.Ordinal)
    {
        ["Caption.CarriedForward"] = "Riporto a nuova pagina",
        ["Caption.BroughtForward"] = "Riporto da pagina precedente",
    };

    [Fact]
    public void ATableOverTwoPages_CarriesTheSubtotalForward()
    {
        var layout = Layout(Table("lines", new PrintArea(10, 40, 190, 200), 9d, 0d, ("Line.Description", "D", 100d), ("Line.Total", "T", 30d)));

        var model = PrintLayoutResolver.Resolve(Draft(layout), Data(60, "10.00"));

        Assert.Equal(2, model.Pages.Count);
        var carried = Assert.Single(model.Pages[0], primitive => Says(primitive, "Riporto a nuova pagina"));
        Assert.True(carried.Bold);
        Assert.Equal("right", carried.Align);
        Assert.Contains(model.Pages[0], primitive => Says(primitive, "420.00") && primitive.Bold);
        Assert.Contains(model.Pages[1], primitive => Says(primitive, "Riporto da pagina precedente"));
        Assert.Contains(model.Pages[1], primitive => Says(primitive, "420.00") && primitive.Bold);
        Assert.DoesNotContain(model.Pages[1], primitive => Says(primitive, "Riporto a nuova pagina"));
        Assert.Equal(60, model.Pages.SelectMany(page => page).Count(primitive => Says(primitive, "10.00") && !primitive.Bold));
    }

    [Fact]
    public void TheCarriedRow_TakesTheLastRowOfThePage_AndTheBroughtRowTheFirstOfTheNext()
    {
        var layout = Layout(Table("lines", new PrintArea(10, 40, 190, 200), 9d, 0d, ("Line.Description", "D", 100d), ("Line.Total", "T", 30d)));

        var model = PrintLayoutResolver.Resolve(Draft(layout), Data(60, "10.00"));

        var rows = model.Pages[0].Count(primitive => Says(primitive, "10.00"));
        var carried = model.Pages[0].Single(primitive => Says(primitive, "Riporto a nuova pagina"));
        var brought = model.Pages[1].Single(primitive => Says(primitive, "Riporto da pagina precedente"));
        Assert.Equal(42, rows);
        Assert.Equal(40d + (43 * 5.5d), carried.Y, precision: 6);
        Assert.Equal(15d + 5.5d, brought.Y, precision: 6);
        Assert.Equal(60 - 42, model.Pages[1].Count(primitive => Says(primitive, "10.00")));
    }

    [Fact]
    public void CarryForward_CanBeSwitchedOff_AndNeedsATotalColumn()
    {
        var off = Layout(TableWith(/*lang=json*/ "{'carry_forward':false,'columns':[{'key':'Line.Description','label':'D','width':100},{'key':'Line.Total','label':'T','width':30}]}"));
        var noTotal = Layout(Table("lines", new PrintArea(10, 40, 190, 200), 9d, 0d, ("Line.Description", "D", 100d)));

        var withoutCarry = PrintLayoutResolver.Resolve(Draft(off), Data(60, "10.00"));
        var withoutTotal = PrintLayoutResolver.Resolve(Draft(noTotal), Data(60, "10.00"));

        Assert.All(withoutCarry.Pages.SelectMany(page => page), primitive => Assert.DoesNotContain("Riporto", primitive.Text, StringComparison.Ordinal));
        Assert.Equal(43, withoutCarry.Pages[0].Count(primitive => Says(primitive, "10.00")));
        Assert.All(withoutTotal.Pages.SelectMany(page => page), primitive => Assert.DoesNotContain("Riporto", primitive.Text, StringComparison.Ordinal));
    }

    [Fact]
    public void AShortTable_HasNoCarriedRows_AndTheLabelsFallBackToEnglish()
    {
        var layout = Layout(Table("lines", new PrintArea(10, 40, 190, 200), 9d, 0d, ("Line.Description", "D", 100d), ("Line.Total", "T", 30d)));

        var single = PrintLayoutResolver.Resolve(Draft(layout), Data(5, "1'000.50"));
        var plain = PrintLayoutResolver.Resolve(Draft(layout), new PrintRenderData(new Dictionary<string, string>(StringComparer.Ordinal), Lines(60, "1'000.50"), "en"));

        Assert.Single(single.Pages);
        Assert.DoesNotContain(single.Pages[0], primitive => Says(primitive, "Riporto a nuova pagina"));
        Assert.Contains(plain.Pages[0], primitive => Says(primitive, "Carried forward"));
        Assert.Contains(plain.Pages[1], primitive => Says(primitive, "Brought forward"));
        Assert.Contains(plain.Pages[0], primitive => Says(primitive, "42'021.00"));
    }

    [Fact]
    public void AnAmountThatIsNotANumber_CountsAsZero()
    {
        var layout = Layout(Table("lines", new PrintArea(10, 40, 190, 200), 9d, 0d, ("Line.Description", "D", 100d), ("Line.Total", "T", 30d)));

        var model = PrintLayoutResolver.Resolve(Draft(layout), Data(60, "n/a"));

        Assert.Contains(model.Pages[0], primitive => Says(primitive, "0.00") && primitive.Bold);
    }

    [Fact]
    public void ABlockThatFlowsAfterTheTable_FollowsTheLastRow()
    {
        var layout = Layout(
            Table("lines", new PrintArea(10, 40, 190, 100), 9d, 0d, ("Line.Description", "D", 100d)),
            Text("totals", new PrintArea(120, 250, 40, 8), "Totals", 10d).AfterTable(),
            Text("terms", new PrintArea(10, 262, 100, 8), "Terms", 10d).AfterTable(),
            Text("fixed", new PrintArea(10, 270, 100, 8), "Fixed", 10d));

        var page = Assert.Single(PrintLayoutResolver.Resolve(Draft(layout), Data(3, "1.00")).Pages);

        const double tableEnd = 40d + (4 * 5.5d);
        Assert.Equal(tableEnd + 2d, page.Single(primitive => Says(primitive, "Totals")).Y, precision: 6);
        Assert.Equal(tableEnd + 2d + 12d, page.Single(primitive => Says(primitive, "Terms")).Y, precision: 6);
        Assert.Equal(270d, page.Single(primitive => Says(primitive, "Fixed")).Y, precision: 6);
    }

    [Fact]
    public void ABlockThatFlowsAfterTheTable_IsOnTheLastPage()
    {
        var layout = Layout(
            Table("lines", new PrintArea(10, 40, 190, 100), 9d, 0d, ("Line.Description", "D", 100d)),
            Text("totals", new PrintArea(120, 250, 40, 8), "Totals", 10d).AfterTable());

        var model = PrintLayoutResolver.Resolve(Draft(layout), Data(100, "1.00"));

        Assert.Equal(3, model.Pages.Count);
        Assert.DoesNotContain(model.Pages[0], primitive => Says(primitive, "Totals"));
        Assert.DoesNotContain(model.Pages[1], primitive => Says(primitive, "Totals"));
        Assert.Equal(15d + (10 * 5.5d) + 2d, model.Pages[2].Single(primitive => Says(primitive, "Totals")).Y, precision: 6);
    }

    [Fact]
    public void ABlockThatDoesNotFitUnderTheTable_MovesToAPageOfItsOwn()
    {
        var layout = Layout(
            Table("lines", new PrintArea(10, 40, 190, 100), 9d, 0d, ("Line.Description", "D", 100d)),
            Text("totals", new PrintArea(120, 250, 40, 8), "Totals", 10d).AfterTable(),
            Text("terms", new PrintArea(10, 262, 100, 8), "Terms", 10d).AfterTable());

        var model = PrintLayoutResolver.Resolve(Draft(layout), Data(91, "1.00"));

        Assert.Equal(3, model.Pages.Count);
        Assert.Equal(15d, model.Pages[2].Single(primitive => Says(primitive, "Totals")).Y, precision: 6);
        Assert.Equal(27d, model.Pages[2].Single(primitive => Says(primitive, "Terms")).Y, precision: 6);
        Assert.DoesNotContain(model.Pages[1], primitive => Says(primitive, "Totals"));
    }

    [Fact]
    public void AContainerThatFlows_MovesItsChildrenWithIt()
    {
        var container = Json(/*lang=json*/ "{'elements':[{'id':'t','type':'table','x':10,'y':40,'width':190,'height':100,'table':{'columns':[{'key':'Line.Description','label':'D','width':100}]}},{'id':'c','type':'container','x':10,'y':200,'width':100,'height':30,'flow':'after_table','children':[{'id':'k','type':'text','x':5,'y':5,'width':50,'height':8,'content':'Child'}]},{'id':'hidden','type':'text','x':10,'y':240,'width':50,'height':8,'content':'Skipped','flow':'after_table','visible_if':'Document.Missing == 1'}]}");

        var page = Assert.Single(PrintLayoutResolver.Resolve(Draft(container), Data(2, "1.00")).Pages);

        Assert.Equal(40d + (3 * 5.5d) + 2d + 5d, page.Single(primitive => Says(primitive, "Child")).Y, precision: 6);
        Assert.DoesNotContain(page, primitive => Says(primitive, "Skipped"));
    }

    [Fact]
    public void FlowWithoutATable_LeavesTheElementWhereItIs()
    {
        var layout = Layout(Text("totals", new PrintArea(120, 250, 40, 8), "Totals", 10d).AfterTable());

        var page = Assert.Single(PrintLayoutResolver.Resolve(Draft(layout), Data(0, "1.00")).Pages);

        Assert.Equal(250d, page.Single(primitive => Says(primitive, "Totals")).Y, precision: 6);
    }

    [Fact]
    public void TheReservedBottomAndLastPageWorkaround_StillWorks()
    {
        var layout = Layout(
            Table("lines", new PrintArea(10, 40, 190, 100), 9d, 100d, ("Line.Description", "D", 100d)),
            Text("totals", new PrintArea(120, 250, 40, 8), "Totals", 10d).OnLastPage());

        var model = PrintLayoutResolver.Resolve(Draft(layout), Data(60, "1.00"));

        Assert.Equal(3, model.Pages.Count);
        Assert.Equal(250d, model.Pages[^1].Single(primitive => Says(primitive, "Totals")).Y, precision: 6);
    }

    [Fact]
    public void ATableOfAnotherElementIsTheAnchor_WhenItEndsLowest()
    {
        var layout = Layout(
            Table("short", new PrintArea(10, 20, 100, 20), 9d, 0d, ("Line.Description", "D", 50d)),
            Text("block", new PrintArea(120, 250, 40, 8), "Block", 10d).AfterTable());

        var page = Assert.Single(PrintLayoutResolver.Resolve(Draft(layout), Data(2, "1.00")).Pages);

        Assert.Equal(20d + (3 * 5.5d) + 2d, page.Single(primitive => Says(primitive, "Block")).Y, precision: 6);
    }

    [Theory]
    [InlineData(10, 40d, 200d, true, 1, 40d + (11 * 5.5d))]
    [InlineData(43, 40d, 287d, false, 1, 40d + (44 * 5.5d))]
    [InlineData(44, 40d, 287d, false, 2, 15d + (2 * 5.5d))]
    [InlineData(44, 40d, 287d, true, 2, 15d + (4 * 5.5d))]
    [InlineData(0, 40d, 287d, true, 1, 40d + 5.5d)]
    public void ThePlan_SpreadsTheRowsOverPages(int lines, double top, double limit, bool carry, int pages, double endY)
    {
        var plan = PrintTablePlan.Create(top, lines, limit, carry);

        Assert.Equal(pages, plan.Pages.Count);
        Assert.Equal(endY, plan.EndY, precision: 6);
        Assert.Equal(lines, plan.Pages.Sum(page => page.RowCount));
        Assert.Equal(carry && pages > 1, plan.Pages[0].CarriedForward);
        Assert.False(plan.Pages[^1].CarriedForward);
    }

    [Fact]
    public void ATinyPage_StillMakesProgressWithACarriedRow()
    {
        var plan = PrintTablePlan.Create(0d, 5, 17d, carryForward: true);

        Assert.Equal(5, plan.Pages.Sum(page => page.RowCount));
        Assert.All(plan.Pages, page => Assert.True(page.RowCount >= 1));
    }

    [Theory]
    [InlineData("1'234.50", true, 1234.50)]
    [InlineData("-10.00", true, -10)]
    [InlineData("42", true, 42)]
    [InlineData("1,5", false, 0)]
    [InlineData("abc", false, 0)]
    [InlineData("", false, 0)]
    [InlineData(null, false, 0)]
    public void Money_IsReadBackFromItsText(string? text, bool parsed, double expected)
    {
        Assert.Equal(parsed, PrintValueFormat.TryParseMoney(text, out var amount));
        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), amount);
        if (parsed)
        {
            Assert.Equal(amount, decimal.Parse(PrintValueFormat.Money(amount).Replace("'", string.Empty, StringComparison.Ordinal), CultureInfo.InvariantCulture));
        }
    }

    [Theory]
    [InlineData(PrintSystemTemplateCatalog.InvoiceItCourtesy)]
    [InlineData(PrintSystemTemplateCatalog.InvoiceSwissQr)]
    [InlineData(PrintSystemTemplateCatalog.QuoteStandard)]
    public void TheSeededInvoicesAndQuotes_FlowTheirTotalsAfterTheTableWithoutReservedSpace(string key)
    {
        var definition = PrintSystemTemplateCatalog.All.Single(candidate => string.Equals(candidate.Key, key, StringComparison.Ordinal));
        var layout = JsonElement.Parse(definition.LayoutSchemaJson);

        var flowing = PrintLayoutWalker.Flatten(layout).Where(element => string.Equals(PrintLayoutJson.GetText(element.Raw, "flow"), "after_table", StringComparison.Ordinal)).ToList();
        var table = Assert.Single(PrintLayoutWalker.OfType(layout, "table"));

        Assert.True(flowing.Count >= 4);
        Assert.DoesNotContain(flowing, element => string.Equals(PrintLayoutJson.GetText(element.Raw, "repeat"), "last", StringComparison.Ordinal));
        Assert.Null(PrintLayoutJson.GetNumber(PrintLayoutJson.Get(table.Raw, "table")!.Value, "reserve_bottom_mm"));
    }

    [Fact]
    public void TheBuilder_MarksAnElementToFlowAfterTheTable()
    {
        var element = Text("t", new PrintArea(1, 2, 3, 4), "x", 10d).AfterTable();

        Assert.Equal("after_table", (string)element["flow"]!);
        _ = Assert.Throws<ArgumentNullException>(() => PrintLayoutBuilder.AfterTable(null!));
        Assert.Empty(PrintLayoutSchemaValidatorFor(element));
    }

    private static IReadOnlyList<PrintLayoutViolation> PrintLayoutSchemaValidatorFor(System.Text.Json.Nodes.JsonObject element)
    {
        var layout = JsonElement.Parse(Layout(element));
        return new PrintLayoutSchemaValidator().Validate(layout, PrintPageGeometry.Of("a4", "portrait"), PrintBindingCatalog.Paths);
    }

    private static System.Text.Json.Nodes.JsonObject TableWith(string tableJson) =>
        (System.Text.Json.Nodes.JsonObject)System.Text.Json.Nodes.JsonNode.Parse(
            "{\"id\":\"lines\",\"type\":\"table\",\"x\":10,\"y\":40,\"width\":190,\"height\":200,\"table\":" + Json(tableJson) + "}")!;

    private static bool Says(PrintPrimitive primitive, string text) => string.Equals(primitive.Text, text, StringComparison.Ordinal);

    private static string Json(string text) => text.Replace('\'', '"');

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> Lines(int count, string total) =>
    [
        .. Enumerable.Range(1, count).Select(index => (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Line.Description"] = "Line " + index.ToString(CultureInfo.InvariantCulture),
            ["Line.Total"] = total,
        }),
    ];

    private static PrintRenderData Data(int lines, string total) => new(Values, Lines(lines, total), "it");

    private static PrintTemplateDraft Draft(string layout) => new(
        "T",
        null,
        "invoice",
        "a4",
        null,
        null,
        "portrait",
        null,
        JsonElement.Parse(layout),
        null,
        false,
        true,
        null,
        []);
}
