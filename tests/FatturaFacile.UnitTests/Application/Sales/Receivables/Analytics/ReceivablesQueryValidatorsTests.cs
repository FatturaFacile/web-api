// <copyright file="ReceivablesQueryValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Analytics;

public sealed class ReceivablesQueryValidatorsTests
{
    private readonly ReceivablesAnalyticsHarness _harness = new();
    private readonly Guid _customer;

    public ReceivablesQueryValidatorsTests()
    {
        _customer = _harness.AddCustomer("Acme").Id;
    }

    [Fact]
    public async Task Dashboard_WithoutCurrency_IsValid() =>
        Assert.True((await Validate(new GetReceivablesDashboardQueryValidator(), new GetReceivablesDashboardQuery())).IsValid);

    [Theory]
    [InlineData("EUR")]
    [InlineData(" chf ")]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Dashboard_WithAThreeLetterOrEmptyCurrency_IsValid(string currency) =>
        Assert.True((await Validate(new GetReceivablesDashboardQueryValidator(), new GetReceivablesDashboardQuery(currency))).IsValid);

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public async Task Dashboard_WithAnotherLengthOfCurrency_IsRejected(string currency)
    {
        var result = await Validate(new GetReceivablesDashboardQueryValidator(), new GetReceivablesDashboardQuery(currency));

        Assert.Equal(["currency"], Fields(result));
        Assert.Equal("The currency field must be 3 characters.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Aging_WithAKnownCustomer_IsValid() =>
        Assert.True((await Validate(AgingValidator(), new GetReceivablesAgingQuery(_customer, "EUR"))).IsValid);

    [Fact]
    public async Task Aging_WithoutCustomer_IsValid() =>
        Assert.True((await Validate(AgingValidator(), new GetReceivablesAgingQuery())).IsValid);

    [Fact]
    public async Task Aging_WithAnUnknownCustomerAndABadCurrency_ReportsBoth()
    {
        var result = await Validate(AgingValidator(), new GetReceivablesAgingQuery(Guid.NewGuid(), "EU"));

        Assert.Equal(["currency", "customer_id"], Fields(result).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected customer id is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Aging_WithAnUnparseableCustomerId_IsRejected() =>
        Assert.Equal(["customer_id"], Fields(await Validate(AgingValidator(), new GetReceivablesAgingQuery(Guid.Empty))));

    [Fact]
    public async Task Dso_WithoutPeriod_IsValid() =>
        Assert.True((await Validate(DsoValidator(), new GetReceivablesDsoQuery(_customer, "EUR"))).IsValid);

    [Theory]
    [InlineData("1")]
    [InlineData("90")]
    [InlineData("3660")]
    [InlineData("")]
    public async Task Dso_WithAPeriodInRange_IsValid(string period) =>
        Assert.True((await Validate(DsoValidator(), new GetReceivablesDsoQuery(PeriodDays: period))).IsValid);

    [Theory]
    [InlineData("abc", "The period days field must be an integer.")]
    [InlineData("1.5", "The period days field must be an integer.")]
    [InlineData("0", "The period days field must be between 1 and 3660.")]
    [InlineData("-5", "The period days field must be between 1 and 3660.")]
    [InlineData("3661", "The period days field must be between 1 and 3660.")]
    public async Task Dso_WithAnInvalidPeriod_IsRejected(string period, string message)
    {
        var result = await Validate(DsoValidator(), new GetReceivablesDsoQuery(PeriodDays: period));

        Assert.Equal(["period_days"], Fields(result));
        Assert.Equal(message, Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Dso_WithAnUnknownCustomerAndABadCurrency_ReportsBoth()
    {
        var result = await Validate(DsoValidator(), new GetReceivablesDsoQuery(Guid.NewGuid(), "E"));

        Assert.Equal(["currency", "customer_id"], Fields(result).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Provision_WithAKnownCustomer_IsValid() =>
        Assert.True((await Validate(new GetBadDebtProvisionQueryValidator(_harness.Receivables.Contacts), new GetBadDebtProvisionQuery(_customer, "EUR"))).IsValid);

    [Fact]
    public async Task Provision_WithAnUnknownCustomerAndABadCurrency_ReportsBoth()
    {
        var result = await Validate(new GetBadDebtProvisionQueryValidator(_harness.Receivables.Contacts), new GetBadDebtProvisionQuery(Guid.NewGuid(), "EURO"));

        Assert.Equal(["currency", "customer_id"], Fields(result).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task PostProvision_WithoutFields_IsValid() =>
        Assert.True((await Validate(new PostBadDebtProvisionCommandValidator(), new PostBadDebtProvisionCommand())).IsValid);

    [Fact]
    public async Task PostProvision_WithAThreeLetterCurrency_IsValid() =>
        Assert.True((await Validate(new PostBadDebtProvisionCommandValidator(), new PostBadDebtProvisionCommand { Currency = new(" CHF ") })).IsValid);

    [Fact]
    public async Task PostProvision_WithANullCurrency_IsValid() =>
        Assert.True((await Validate(new PostBadDebtProvisionCommandValidator(), new PostBadDebtProvisionCommand { Currency = new(null) })).IsValid);

    [Fact]
    public async Task PostProvision_WithABadCurrency_IsRejected()
    {
        var result = await Validate(new PostBadDebtProvisionCommandValidator(), new PostBadDebtProvisionCommand { Currency = new("EU") });

        Assert.Equal(["currency"], Fields(result));
    }

    [Fact]
    public async Task SaveRates_WithRatesInRange_IsValid()
    {
        var command = Rates(("current", 0m), ("1_30", 12.5m), ("121_plus", 100m));

        Assert.True((await Validate(new SaveProvisionRatesCommandValidator(), command)).IsValid);
    }

    [Fact]
    public async Task SaveRates_IgnoresTheKeysThatAreNotBuckets() =>
        Assert.True((await Validate(new SaveProvisionRatesCommandValidator(), Rates(("current", 5m), ("unknown", 500m)))).IsValid);

    [Fact]
    public async Task SaveRates_WithoutRates_IsRequired()
    {
        var result = await Validate(new SaveProvisionRatesCommandValidator(), new SaveProvisionRatesCommand());

        Assert.Equal(["rates"], Fields(result));
        Assert.Equal("The rates field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task SaveRates_WithNullRates_IsRequired() =>
        Assert.Equal(["rates"], Fields(await Validate(new SaveProvisionRatesCommandValidator(), new SaveProvisionRatesCommand { Rates = new(null) })));

    [Fact]
    public async Task SaveRates_WithAnEmptyMap_IsRequired() =>
        Assert.Equal(["rates"], Fields(await Validate(new SaveProvisionRatesCommandValidator(), Rates())));

    [Fact]
    public async Task SaveRates_WithRatesOutOfRange_NamesEveryBucket()
    {
        var result = await Validate(new SaveProvisionRatesCommandValidator(), Rates(("current", -1m), ("31_60", 100.01m), ("1_30", 10m)));

        Assert.Equal(["rates.31_60", "rates.current"], Fields(result).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The rates.current field must be between 0 and 100.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AgingReport_WithoutFields_IsValid() =>
        Assert.True((await Validate(AgingReportValidator(), new GetReceivablesAgingReportQuery())).IsValid);

    [Fact]
    public async Task AgingReport_WithADateAndACustomer_IsValid() =>
        Assert.True((await Validate(AgingReportValidator(), new GetReceivablesAgingReportQuery("2026-06-30", _customer))).IsValid);

    [Theory]
    [InlineData("30/06/2026")]
    [InlineData("2026-13-01")]
    [InlineData("tomorrow")]
    public async Task AgingReport_WithABadDate_IsRejected(string asOf)
    {
        var result = await Validate(AgingReportValidator(), new GetReceivablesAgingReportQuery(asOf));

        Assert.Equal(["as_of"], Fields(result));
        Assert.Equal("The as of field must be a valid date.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task AgingReport_WithAnUnknownCustomer_IsRejected() =>
        Assert.Equal(["customer_id"], Fields(await Validate(AgingReportValidator(), new GetReceivablesAgingReportQuery(null, Guid.NewGuid()))));

    [Fact]
    public async Task SalesRegister_WithAPeriodAndAKnownType_IsValid() =>
        Assert.True((await Validate(new GetSalesRegisterQueryValidator(), new GetSalesRegisterQuery("2026-01-01", "2026-12-31", "TD01"))).IsValid);

    [Fact]
    public async Task SalesRegister_WithoutType_IsValid() =>
        Assert.True((await Validate(new GetSalesRegisterQueryValidator(), new GetSalesRegisterQuery("2026-01-01", "2026-01-01"))).IsValid);

    [Fact]
    public async Task SalesRegister_WithAnEmptyTypeAndALeapYearRange_IsValid() =>
        Assert.True((await Validate(new GetSalesRegisterQueryValidator(), new GetSalesRegisterQuery("2024-02-29", "2025-02-28", " "))).IsValid);

    [Fact]
    public async Task SalesRegister_WithoutDates_RequiresThem()
    {
        var result = await Validate(new GetSalesRegisterQueryValidator(), new GetSalesRegisterQuery(null, null));

        Assert.Equal(["from", "to"], Fields(result).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The from field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The to field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task SalesRegister_WithBadDates_ReportsThem()
    {
        var result = await Validate(new GetSalesRegisterQueryValidator(), new GetSalesRegisterQuery("x", "y"));

        Assert.Equal(["from", "to"], Fields(result).Order(StringComparer.Ordinal));
        Assert.All(result.Errors, e => Assert.EndsWith("must be a valid date.", e.ErrorMessage, StringComparison.Ordinal));
    }

    [Fact]
    public async Task SalesRegister_WithAnEndBeforeTheStart_IsRejected()
    {
        var result = await Validate(new GetSalesRegisterQueryValidator(), new GetSalesRegisterQuery("2026-06-30", "2026-06-29"));

        Assert.Equal(["to"], Fields(result));
        Assert.Equal("The to field must be a date after or equal to from.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task SalesRegister_WithAPeriodOverAYear_IsRejected()
    {
        var result = await Validate(new GetSalesRegisterQueryValidator(), new GetSalesRegisterQuery("2026-01-01", "2027-01-02"));

        Assert.Equal(["to"], Fields(result));
        Assert.Equal("The to field must not be more than one year after from.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task SalesRegister_WithAnUnknownType_IsRejected()
    {
        var result = await Validate(new GetSalesRegisterQueryValidator(), new GetSalesRegisterQuery("2026-01-01", "2026-01-31", "TD99"));

        Assert.Equal(["document_type"], Fields(result));
        Assert.Equal("The selected document type is invalid.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public void Rules_RejectANullBuilder()
    {
        Assert.Throws<ArgumentNullException>(() => ReceivablesQueryRules.ValidCurrency<GetReceivablesAgingQuery>(null!));
        Assert.Throws<ArgumentNullException>(() => ReceivablesQueryRules.ValidDate<GetReceivablesAgingReportQuery>(null!, "as_of"));
        Assert.Throws<ArgumentNullException>(() => ReceivablesQueryRules.ExistingCustomer<GetReceivablesAgingQuery>(null!, _harness.Receivables.Contacts));
    }

    [Fact]
    public void Rules_RejectAMissingRepositoryOrField()
    {
        var validator = new InlineValidator<GetReceivablesAgingQuery>();

        Assert.Throws<ArgumentNullException>(() => validator.RuleFor(q => q.CustomerId).ExistingCustomer(null!));
        Assert.Throws<ArgumentException>(() => new InlineValidator<GetReceivablesAgingReportQuery>().RuleFor(q => q.AsOf).ValidDate(" "));
    }

    [Theory]
    [InlineData("2026-06-30", true)]
    [InlineData(" 2026-06-30 ", true)]
    [InlineData("2026-02-30", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void TryParseDate_ReadsOnlyTheIsoDay(string? text, bool valid)
    {
        Assert.Equal(valid, ReceivablesQueryRules.TryParseDate(text, out var date));
        Assert.Equal(valid ? new DateOnly(2026, 6, 30) : default, date);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(" ", null)]
    [InlineData(" eur ", "EUR")]
    public void NormalizeCurrency_UppercasesAndTrims(string? text, string? expected) =>
        Assert.Equal(expected, ReceivablesQueryRules.NormalizeCurrency(text));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ReadDate_OfNothing_IsNull(string? text) =>
        Assert.Null(ReceivablesQueryRules.ReadDate(text));

    [Fact]
    public void ReadDate_ParsesTheDay() =>
        Assert.Equal(new DateOnly(2026, 6, 30), ReceivablesQueryRules.ReadDate(" 2026-06-30 "));

    private static SaveProvisionRatesCommand Rates(params (string Key, decimal Rate)[] entries) =>
        new() { Rates = new(entries.ToDictionary(r => r.Key, r => r.Rate, StringComparer.Ordinal)) };

    private static async Task<ValidationResult> Validate<T>(IValidator<T> validator, T instance) =>
        await validator.ValidateAsync(instance);

    private static IEnumerable<string> Fields(ValidationResult result) => result.Errors.Select(e => e.PropertyName);

    private GetReceivablesAgingQueryValidator AgingValidator() => new(_harness.Receivables.Contacts);

    private GetReceivablesDsoQueryValidator DsoValidator() => new(_harness.Receivables.Contacts);

    private GetReceivablesAgingReportQueryValidator AgingReportValidator() => new(_harness.Receivables.Contacts);
}
