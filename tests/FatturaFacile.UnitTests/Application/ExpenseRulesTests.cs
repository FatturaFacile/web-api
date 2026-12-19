// <copyright file="ExpenseRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The small rules of expense management: rounding, statuses, jurisdictions, violations, merchants, errors and mapping.</summary>
public sealed class ExpenseRulesTests
{
    /// <summary>The mapping profile is valid and maps the rate and the card.</summary>
    [Fact]
    public void MappingProfile_IsValid_AndMapsTheEntities()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<ExpenseMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();

        var rate = mapper.Map<ExpenseAciRateDto>(new ExpenseAciVehicleRate { VehicleCode = "PANDA", RatePerKm = 0.39m, ValidFrom = new DateOnly(2028, 1, 1) });
        var card = mapper.Map<ExpenseCardAccountDto>(new ExpenseCardAccount { HolderName = "Ada", CardLast4 = "4242" });

        Assert.Equal("PANDA", rate.VehicleCode);
        Assert.Equal(0.39m, rate.RatePerKm);
        Assert.Null(rate.ValidTo);
        Assert.Equal("Ada", card.HolderName);
        Assert.Equal("4242", card.CardLast4);
    }

    /// <summary>Amounts round half away from zero and are written with a fixed number of decimals.</summary>
    [Fact]
    public void Money_RoundsAwayFromZero_AndWritesFixedDecimals()
    {
        Assert.Equal(1.01m, ExpenseMoney.Round(1.005m));
        Assert.Equal(-1.01m, ExpenseMoney.Round(-1.005m));
        Assert.Equal(0.1235m, ExpenseMoney.Round(0.12345m, 4));
        Assert.Equal("12.50", ExpenseMoney.Text(12.5m));
        Assert.Equal("0.6000", ExpenseMoney.Text(0.6m, 4));
    }

    /// <summary>The report statuses allow the moves of the workflow and only a draft or rejected report can be edited.</summary>
    [Fact]
    public void ReportStatuses_AllowTheWorkflow()
    {
        Assert.True(ExpenseReportStatuses.CanMove("draft", "submitted"));
        Assert.True(ExpenseReportStatuses.CanMove("submitted", "under_review"));
        Assert.True(ExpenseReportStatuses.CanMove("under_review", "approved"));
        Assert.True(ExpenseReportStatuses.CanMove("rejected", "draft"));
        Assert.True(ExpenseReportStatuses.CanMove("approved", "posted"));
        Assert.True(ExpenseReportStatuses.CanMove("posted", "reimbursed"));
        Assert.False(ExpenseReportStatuses.CanMove("draft", "approved"));
        Assert.False(ExpenseReportStatuses.CanMove("reimbursed", "draft"));
        Assert.False(ExpenseReportStatuses.CanMove("cancelled", "draft"));
        Assert.Empty(ExpenseReportStatuses.Next("unknown"));
        Assert.True(ExpenseReportStatuses.IsEditable("draft"));
        Assert.True(ExpenseReportStatuses.IsEditable("rejected"));
        Assert.False(ExpenseReportStatuses.IsEditable("submitted"));
        Assert.Equal(8, ExpenseReportStatuses.All.Count);
        Assert.Equal(["draft", "submitted", "under_review", "rejected"], ExpenseReportStatuses.Open);
        Assert.Equal(["approved", "posted"], ExpenseReportStatuses.Unpaid);
    }

    /// <summary>A Swiss company has the Swiss jurisdiction, every other country the Italian one.</summary>
    [Fact]
    public void Jurisdiction_FollowsTheCountry()
    {
        Assert.Equal("CH", ExpenseJurisdictions.OfCountry("CH"));
        Assert.Equal("CH", ExpenseJurisdictions.OfCountry(" ch "));
        Assert.Equal("IT", ExpenseJurisdictions.OfCountry("DE"));
        Assert.Equal("IT", ExpenseJurisdictions.OfCountry(null));
    }

    /// <summary>The violations are stored as JSON and read back; unreadable text means none, and a blocking one is found.</summary>
    [Fact]
    public void Violations_RoundTrip_AndFindTheBlockingOnes()
    {
        var warning = ExpenseViolations.Create("vat_not_recoverable", ExpenseSeverities.Warning);
        var blocking = ExpenseViolations.Create("receipt_required", ExpenseSeverities.Blocking, ("threshold", "25.00"));

        var json = ExpenseViolations.Serialize([warning, blocking]);
        var back = ExpenseViolations.Parse(json);

        Assert.Null(ExpenseViolations.Serialize([]));
        Assert.Equal(2, back.Count);
        Assert.Equal("25.00", back[1].Params["threshold"]);
        Assert.Empty(ExpenseViolations.Parse(null));
        Assert.Empty(ExpenseViolations.Parse("  "));
        Assert.Empty(ExpenseViolations.Parse("{not json"));
        Assert.Empty(ExpenseViolations.Parse("null"));
        Assert.True(ExpenseViolations.HasBlocking(new ExpenseLine { PolicyViolationsJson = json }));
        Assert.False(ExpenseViolations.HasBlocking(new ExpenseLine { PolicyViolationsJson = ExpenseViolations.Serialize([warning]) }));
        Assert.False(ExpenseViolations.HasBlocking(new ExpenseLine()));
    }

    /// <summary>The merchant name is reduced to lower-case letters and digits without accents.</summary>
    [Fact]
    public void MerchantNames_AreNormalized()
    {
        Assert.Equal("cafe zurich 24", ExpenseDuplicateDetector.NormalizeMerchant("  CafÃ©   ZÃ¼rich!! 24 "));
        Assert.Equal(string.Empty, ExpenseDuplicateDetector.NormalizeMerchant("***"));
        Assert.Equal("ristorante da mario", ExpenseDuplicateDetector.NormalizeMerchant("Ristorante \"Da Mario\""));
    }

    /// <summary>The business errors carry the code the client translates and the field it is reported under.</summary>
    [Fact]
    public void Errors_CarryTheirCodeAndField()
    {
        Assert.Equal("expense_forbidden", ExpenseErrors.Forbidden().Code);
        Assert.Equal("expense_card_account_not_found", ExpenseErrors.CardAccountNotFound().Code);
        Assert.Equal("expense_card_transaction_not_found", ExpenseErrors.CardTransactionNotFound().Code);
        Assert.Equal("expense_line_not_found", ExpenseErrors.LineNotFound().Code);
        Assert.Equal("category_id", ExpenseErrors.CategoryNotFound().Field);
        Assert.Equal("matches", ExpenseErrors.CardTransactionMismatch().Field);
        Assert.Equal("matches", ExpenseErrors.CardTransactionAlreadyMatched().Field);
        Assert.Equal("100.00", ExpenseErrors.AmountExceedsTransaction("100.00").Parameters["amount"]);
        Assert.Equal("ignored", ExpenseErrors.InvalidTransition("ignored", "matched").Parameters["from"]);
        Assert.Equal("expense_report_not_editable", ExpenseErrors.ReportNotEditable().Code);
        Assert.Equal("PANDA", ExpenseErrors.VehicleRateNotFound("PANDA").Parameters["vehicle"]);
    }
}
