// <copyright file="PayrollBucketBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PayrollBucketBuilderTests
{
    private static readonly Guid Salary = Guid.NewGuid();
    private static readonly Guid Employer = Guid.NewGuid();
    private static readonly Guid Allowance = Guid.NewGuid();
    private static readonly Guid Payable = Guid.NewGuid();
    private static readonly Guid Social = Guid.NewGuid();
    private static readonly Guid Tax = Guid.NewGuid();
    private static readonly Guid Benefit = Guid.NewGuid();
    private static readonly Guid Rounding = Guid.NewGuid();

    [Fact]
    public void Build_AnEarningIsDebitedToSalaryCost_AndThePayoutCreditedToTheEmployees()
    {
        var buckets = PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100"}""", /*lang=json,strict*/ """{"1000":"Earning"}""", payout: "100"));

        Assert.Equal([new PayrollBucket(Salary, 100m, 0m, "salary cost"), new PayrollBucket(Payable, 0m, 100m, "employee payable")], buckets);
    }

    [Fact]
    public void Build_ANegativeEarningIsCredited_AndAZeroAmountIsSkipped()
    {
        var buckets = PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100","1010":"-10","1020":"0"}""", /*lang=json,strict*/ """{"1000":"Earning","1010":"Earning","1020":"Earning"}""", payout: "90"));

        Assert.Equal([new PayrollBucket(Salary, 100m, 10m, "salary cost"), new PayrollBucket(Payable, 0m, 90m, "employee payable")], buckets);
    }

    [Fact]
    public void Build_ATaxDeductionIsCreditedToTheTaxAuthorities()
    {
        var buckets = PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100","9050":"20"}""", /*lang=json,strict*/ """{"1000":"Earning","9050":"Deduction"}""", payout: "80"));

        Assert.Contains(new PayrollBucket(Tax, 0m, 20m, "deduction"), buckets);
    }

    [Fact]
    public void Build_ASocialContributionOfTheEmployerIsACostAndALiability()
    {
        var buckets = PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100","9500":"10"}""", /*lang=json,strict*/ """{"1000":"Earning","9500":"Employer"}""", payout: "100"));

        Assert.Contains(new PayrollBucket(Employer, 10m, 0m, "employer cost"), buckets);
        Assert.Contains(new PayrollBucket(Social, 0m, 10m, "contribution"), buckets);
    }

    [Fact]
    public void Build_ABenefitInKindIsACostCreditedToItsOwnAccount()
    {
        var buckets = PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100","1500":"30"}""", /*lang=json,strict*/ """{"1000":"Earning","1500":"NonCash"}""", payout: "100"));

        Assert.Contains(new PayrollBucket(Salary, 130m, 0m, "salary cost"), buckets);
        Assert.Contains(new PayrollBucket(Benefit, 0m, 30m, "benefit in kind"), buckets);
    }

    [Fact]
    public void Build_AnExpenseAllowanceIsDebited_AndInformationIsIgnored()
    {
        var buckets = PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"2000":"40","3000":"999","4000":"5"}""", /*lang=json,strict*/ """{"2000":"Expense","3000":"Information"}""", payout: "40"));

        Assert.Equal([new PayrollBucket(Allowance, 40m, 0m, "expense allowance"), new PayrollBucket(Payable, 0m, 40m, "employee payable")], buckets);
    }

    [Fact]
    public void Build_ACodeWithItsOwnAccountReplacesTheAccountOfItsRole()
    {
        var own = Guid.NewGuid();
        var settings = Settings();
        settings.SetWageTypeAccounts(new Dictionary<string, Guid?>(StringComparer.Ordinal) { ["ADV"] = own });

        var buckets = PayrollBucketBuilder.Build(settings, Payload(/*lang=json,strict*/ """{"1000":"100","ADV":"10"}""", /*lang=json,strict*/ """{"1000":"Earning","ADV":"Deduction"}""", payout: "90"));

        Assert.Contains(new PayrollBucket(own, 0m, 10m, "deduction"), buckets);
    }

    [Fact]
    public void Build_APayoutThatMissesByLessThanThreeCentimesPerPayslipGoesToRounding()
    {
        var buckets = PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100"}""", /*lang=json,strict*/ """{"1000":"Earning"}""", payout: "99.98", payslips: 1));

        Assert.Equal(new PayrollBucket(Rounding, 0m, 0.02m, "payroll rounding"), buckets[^1]);
    }

    [Fact]
    public void Build_ADebitRoundingDifferenceIsCreditedBack()
    {
        var buckets = PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100"}""", /*lang=json,strict*/ """{"1000":"Earning"}""", payout: "100.02", payslips: 1));

        Assert.Equal(new PayrollBucket(Rounding, 0.02m, 0m, "payroll rounding"), buckets[^1]);
    }

    [Fact]
    public void Build_ARunThatDoesNotBalanceIsRefused()
    {
        var error = Assert.Throws<RequestValidationException>(() => PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100"}""", /*lang=json,strict*/ """{"1000":"Earning"}""", payout: "90")));

        Assert.Equal("Payroll posting refused: the run does not balance, difference 10.00.", PayrollPostingErrors.ReasonOf(error));
    }

    [Fact]
    public void Build_AMissingAccountIsRefusedWithItsRole()
    {
        var error = Assert.Throws<RequestValidationException>(() => PayrollBucketBuilder.Build(settings: null, Payload(/*lang=json,strict*/ """{"1000":"100"}""", /*lang=json,strict*/ """{"1000":"Earning"}""", payout: "100")));

        Assert.Equal("Payroll posting refused: configure the salary cost account in the payroll ledger settings.", PayrollPostingErrors.ReasonOf(error));
    }

    [Fact]
    public void Build_ADeductionThatIsNeitherTaxNorSocialNeedsItsOwnAccount()
    {
        var error = Assert.Throws<RequestValidationException>(() => PayrollBucketBuilder.Build(Settings(), Payload(/*lang=json,strict*/ """{"1000":"100","ADV":"10"}""", /*lang=json,strict*/ """{"1000":"Earning","ADV":"Deduction"}""", payout: "90")));

        Assert.Equal("Payroll posting refused: wage type ADV (Deduction) has no account. Map it in the payroll ledger settings.", PayrollPostingErrors.ReasonOf(error));
    }

    [Fact]
    public void Build_WithoutAPayoutOrAmounts_BuildsNothing() =>
        Assert.Empty(PayrollBucketBuilder.Build(Settings(), PayrollPostingPayload.Parse("{}")));

    [Fact]
    public void Build_RejectsAMissingPayload() =>
        Assert.Throws<ArgumentNullException>(() => PayrollBucketBuilder.Build(Settings(), payload: null!));

    private static PayrollLedgerSetting Settings()
    {
        var settings = new PayrollLedgerSetting();
        settings.SetAccount(PayrollAccountFields.SalaryExpense, Salary);
        settings.SetAccount(PayrollAccountFields.EmployerCost, Employer);
        settings.SetAccount(PayrollAccountFields.ExpenseAllowance, Allowance);
        settings.SetAccount(PayrollAccountFields.EmployeePayable, Payable);
        settings.SetAccount(PayrollAccountFields.SocialPayable, Social);
        settings.SetAccount(PayrollAccountFields.TaxPayable, Tax);
        settings.SetAccount(PayrollAccountFields.NonCashBenefit, Benefit);
        settings.SetAccount(PayrollAccountFields.Rounding, Rounding);
        return settings;
    }

    private static PayrollPostingPayload Payload(string amounts, string kinds, string payout, int payslips = 1) =>
        PayrollPostingPayload.Parse($$"""{"year":2026,"month":3,"totals":{"payout_amount":"{{payout}}"},"amounts_by_code":{{amounts}},"kinds":{{kinds}},"payslip_count":{{payslips.ToString(System.Globalization.CultureInfo.InvariantCulture)}}}""");
}
