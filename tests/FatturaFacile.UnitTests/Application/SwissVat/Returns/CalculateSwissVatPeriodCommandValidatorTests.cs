// <copyright file="CalculateSwissVatPeriodCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Returns;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class CalculateSwissVatPeriodCommandValidatorTests
{
    private readonly CalculateSwissVatPeriodCommandValidator _validator = new();

    [Fact]
    public void YearAndNumberAreRequired() =>
        Assert.Equal(["fiscal_year", "period_number"], Keys(new CalculateSwissVatPeriodCommand()));

    [Fact]
    public void OutOfRangeValuesAreRefused() =>
        Assert.Equal(
            ["accounting_method", "consideration_basis", "fiscal_year", "period_number", "period_type", "reductions_box_235"],
            Keys(new CalculateSwissVatPeriodCommand { FiscalYear = 2017, PeriodNumber = 13, PeriodType = "x", AccountingMethod = "x", ConsiderationBasis = "x", ReductionsBox235 = -1m }));

    [Fact]
    public void LinesAreCheckedOneByOne() =>
        Assert.Equal(
            [
                "purchase_lines.0.afc_box",
                "purchase_lines.0.input_vat_amount",
                "sales_lines.0.afc_box",
                "sales_lines.0.exemption_type",
                "sales_lines.0.net_amount",
                "sales_lines.0.sss_rate",
                "sales_lines.0.tax_rate",
            ],
            Keys(Valid() with
            {
                SalesLines = [new(null, 101m, null, "x", new string('9', 11), 11m, false)],
                PurchaseLines = [new(null, null, new string('9', 11), null)],
            }));

    [Fact]
    public void ACompleteCommandPasses() =>
        Assert.Empty(Keys(Valid() with
        {
            PeriodType = "monthly",
            AccountingMethod = "effective",
            ConsiderationBasis = "agreed",
            ReductionsBox235 = 0m,
            SalesLines = [new(1m, 8.1m, 0.08m, "none", "303", 6.2m, true)],
            PurchaseLines = [new(null, 1m, "405", false)],
            OtherFlows = new SwissVatOtherFlowsData(1m, 2m),
        }));

    private static CalculateSwissVatPeriodCommand Valid() => new() { FiscalYear = 2026, PeriodNumber = 1 };

    private string[] Keys(CalculateSwissVatPeriodCommand command) =>
        [.. _validator.Validate(command).Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal)];
}
