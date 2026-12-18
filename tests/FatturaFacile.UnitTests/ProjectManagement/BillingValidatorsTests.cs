// <copyright file="BillingValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Billing;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The validators of the billing routes.</summary>
public sealed class BillingValidatorsTests
{
    /// <summary>A contract needs a known billing model.</summary>
    [Fact]
    public void Contract_NeedsAKnownModel()
    {
        var validator = new UpsertBillingContractCommandValidator();

        Assert.Contains(validator.Validate(new UpsertBillingContractCommand()).Errors, e => string.Equals(e.PropertyName, "billing_model", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new UpsertBillingContractCommand { BillingModel = new Optional<string?>("lump") }).Errors, e => string.Equals(e.PropertyName, "billing_model", StringComparison.Ordinal));
        Assert.Empty(validator.Validate(new UpsertBillingContractCommand { BillingModel = new Optional<string?>("hybrid") }).Errors);
    }

    /// <summary>Codes, percentages, amounts and the version are checked.</summary>
    [Fact]
    public void Contract_ChecksTheTerms()
    {
        var command = new UpsertBillingContractCommand
        {
            BillingModel = new Optional<string?>("time_and_materials"),
            FiscalJurisdiction = new Optional<string?>("DE"),
            CurrencyCode = new Optional<string?>("EURO"),
            ContractTotalValue = new Optional<decimal?>(-1m),
            AdvancePaymentPercent = new Optional<decimal?>(101m),
            AdvancePaymentAmount = new Optional<decimal?>(-5m),
            RetentionGuaranteePercent = new Optional<decimal?>(120m),
            RetentionReleaseRule = new Optional<string?>("never"),
            CapAmount = new Optional<decimal?>(-1m),
            MarkupPercent = new Optional<decimal?>(1001m),
            PrepaidHoursAllowance = new Optional<decimal?>(-1m),
            PrepaidAmountAllowance = new Optional<decimal?>(-1m),
            LowBalanceAlertThresholdPercent = new Optional<decimal?>(101m),
            Cig = new Optional<string?>("ABC"),
            Cup = new Optional<string?>("ABCDEFGHIJKLM-+"),
            ContractReference = new Optional<string?>(new string('x', 101)),
            ExpectedVersion = new Optional<int?>(0),
        };

        var fields = new UpsertBillingContractCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);

        foreach (var expected in new[]
        {
            "fiscal_jurisdiction", "currency_code", "contract_total_value", "advance_payment_percent", "advance_payment_amount", "retention_guarantee_percent",
            "retention_release_rule", "cap_amount", "markup_percent", "prepaid_hours_allowance", "prepaid_amount_allowance", "low_balance_alert_threshold_percent",
            "cig", "cup", "contract_reference", "expected_version",
        })
        {
            Assert.Contains(expected, fields);
        }
    }

    /// <summary>A valid CIG and CUP pass, an explicit null is accepted.</summary>
    [Fact]
    public void Contract_AcceptsValidCodes()
    {
        var command = new UpsertBillingContractCommand
        {
            BillingModel = new Optional<string?>("sal_progress"),
            CurrencyCode = new Optional<string?>("CHF"),
            Cig = new Optional<string?>("ABCDE12345"),
            Cup = new Optional<string?>("ABCDEFGHIJ12345"),
            ContractReference = new Optional<string?>(null),
        };

        Assert.Empty(new UpsertBillingContractCommandValidator().Validate(command).Errors);
    }

    /// <summary>A status move needs a known status.</summary>
    [Fact]
    public void Status_NeedsAKnownStatus()
    {
        var validator = new ChangeBillingStatusCommandValidator();

        Assert.Contains(validator.Validate(new ChangeBillingStatusCommand()).Errors, e => string.Equals(e.PropertyName, "billing_status", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ChangeBillingStatusCommand { BillingStatus = new Optional<string?>("gone") }).Errors, e => string.Equals(e.PropertyName, "billing_status", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new ChangeBillingStatusCommand { BillingStatus = new Optional<string?>("active"), ExpectedVersion = new Optional<int?>(0) }).Errors, e => string.Equals(e.PropertyName, "expected_version", StringComparison.Ordinal));
        Assert.Empty(validator.Validate(new ChangeBillingStatusCommand { BillingStatus = new Optional<string?>("closed") }).Errors);
    }

    /// <summary>The routes that invoice need the VAT rate between 0 and 100.</summary>
    [Fact]
    public void TaxRate_IsRequiredAndBounded()
    {
        var draft = new DraftTimeAndMaterialsCommandValidator();
        var milestone = new BillMilestoneCommandValidator();
        var approve = new ApproveSalCommandValidator();

        Assert.NotEmpty(draft.Validate(new DraftTimeAndMaterialsCommand()).Errors);
        Assert.NotEmpty(draft.Validate(new DraftTimeAndMaterialsCommand { TaxRate = new Optional<decimal?>(101m) }).Errors);
        Assert.Empty(draft.Validate(new DraftTimeAndMaterialsCommand { TaxRate = new Optional<decimal?>(22m) }).Errors);
        Assert.NotEmpty(milestone.Validate(new BillMilestoneCommand()).Errors);
        Assert.Empty(milestone.Validate(new BillMilestoneCommand { TaxRate = new Optional<decimal?>(0m) }).Errors);
        Assert.NotEmpty(approve.Validate(new ApproveSalCommand { TaxRate = new Optional<decimal?>(-1m) }).Errors);
        Assert.Contains(approve.Validate(new ApproveSalCommand { TaxRate = new Optional<decimal?>(8.1m), ApprovedBy = new Optional<string?>(new string('x', 151)) }).Errors, e => string.Equals(e.PropertyName, "approved_by", StringComparison.Ordinal));
    }

    /// <summary>A certificate needs its period and a completion above 0 and up to 100.</summary>
    [Fact]
    public void Certificate_ChecksThePeriodAndTheCompletion()
    {
        var validator = new CreateSalCertificateCommandValidator();
        var valid = new CreateSalCertificateCommand
        {
            PeriodStartDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            PeriodEndDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 31)),
            CumulativeCompletionPercent = new Optional<decimal?>(25m),
        };

        Assert.Empty(validator.Validate(valid).Errors);
        Assert.NotEmpty(validator.Validate(new CreateSalCertificateCommand()).Errors);
        Assert.Contains(validator.Validate(valid with { PeriodEndDate = new Optional<DateOnly?>(new DateOnly(2025, 12, 31)) }).Errors, e => string.Equals(e.PropertyName, "period_end_date", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(valid with { CumulativeCompletionPercent = new Optional<decimal?>(0m) }).Errors, e => string.Equals(e.PropertyName, "cumulative_completion_percent", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(valid with { CumulativeCompletionPercent = new Optional<decimal?>(100.5m) }).Errors, e => string.Equals(e.PropertyName, "cumulative_completion_percent", StringComparison.Ordinal));
        Assert.Empty(validator.Validate(valid with { CumulativeCompletionPercent = new Optional<decimal?>(100m) }).Errors);
        Assert.Contains(validator.Validate(valid with { Notes = new Optional<string?>(new string('n', 501)) }).Errors, e => string.Equals(e.PropertyName, "notes", StringComparison.Ordinal));
    }

    /// <summary>The reasons and the amounts of the other routes are bounded.</summary>
    [Fact]
    public void ReasonsAndAmounts_AreBounded()
    {
        Assert.Contains(new CancelSalCommandValidator().Validate(new CancelSalCommand { Reason = new Optional<string?>(new string('r', 1001)) }).Errors, e => string.Equals(e.PropertyName, "reason", StringComparison.Ordinal));
        Assert.Empty(new CancelSalCommandValidator().Validate(new CancelSalCommand()).Errors);
        var release = new ReleaseRetentionCommandValidator();
        Assert.Empty(release.Validate(new ReleaseRetentionCommand()).Errors);
        Assert.Contains(release.Validate(new ReleaseRetentionCommand { Amount = new Optional<decimal?>(0m) }).Errors, e => string.Equals(e.PropertyName, "amount", StringComparison.Ordinal));
        Assert.Contains(release.Validate(new ReleaseRetentionCommand { Reason = new Optional<string?>(new string('r', 256)) }).Errors, e => string.Equals(e.PropertyName, "reason", StringComparison.Ordinal));
    }

    /// <summary>The date of the preview must be a Y-m-d date.</summary>
    [Fact]
    public void Preview_NeedsAYmdDate()
    {
        var validator = new PreviewTimeAndMaterialsQueryValidator();

        Assert.Empty(validator.Validate(new PreviewTimeAndMaterialsQuery()).Errors);
        Assert.Empty(validator.Validate(new PreviewTimeAndMaterialsQuery { UpToDate = "2026-03-31" }).Errors);
        Assert.Contains(validator.Validate(new PreviewTimeAndMaterialsQuery { UpToDate = "31/03/2026" }).Errors, e => string.Equals(e.PropertyName, "up_to_date", StringComparison.Ordinal));
    }
}
