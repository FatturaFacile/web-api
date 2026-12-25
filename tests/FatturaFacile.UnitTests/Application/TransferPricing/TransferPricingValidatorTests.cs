// <copyright file="TransferPricingValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;

namespace FatturaFacile.UnitTests.Application.TransferPricing;

public sealed class TransferPricingValidatorTests
{
    [Fact]
    public void Agreement_OutOfRangeValues_AreRefused()
    {
        var command = new SaveAgreementCommand
        {
            Id = Guid.NewGuid(),
            Title = new(string.Empty),
            ServiceCategory = new("OTHER"),
            MarkupPercentage = new(101m),
            DriverCertifiedValues = new(new DriverCertificationDto(-1m, new string('x', 161), null, null, null)),
            SharedCostCenterIds = new([null]),
            ClassificationRules = new(
            [
                new ClassificationRuleDto(new Dictionary<string, string>(StringComparer.Ordinal), "OTHER"),
                new ClassificationRuleDto(new Dictionary<string, string>(StringComparer.Ordinal) { ["cost_center_id"] = "x" }, "ELIGIBLE_DIRECT"),
            ]),
        };

        var fields = new SaveAgreementCommandValidator().Validate(command).Errors.ConvertAll(e => e.PropertyName);

        Assert.Contains("title", fields);
        Assert.Contains("service_category", fields);
        Assert.Contains("markup_percentage", fields);
        Assert.Contains("driver_certified_values.value", fields);
        Assert.Contains("driver_certified_values.certified_by", fields);
        Assert.Contains("shared_cost_center_ids.0", fields);
        Assert.Contains("classification_rules.0.match", fields);
        Assert.Contains("classification_rules.0.classification", fields);
        Assert.Contains("classification_rules.1.match.cost_center_id", fields);
    }

    [Fact]
    public void Agreement_ChangeWithoutFields_IsAccepted() =>
        Assert.True(new SaveAgreementCommandValidator().Validate(new SaveAgreementCommand { Id = Guid.NewGuid() }).IsValid);

    [Fact]
    public void Benchmark_Creation_RequiresTheStudy()
    {
        var fields = new SaveBenchmarkCommandValidator().Validate(new SaveBenchmarkCommand { FiscalYear = new(1999) }).Errors.ConvertAll(e => e.PropertyName);

        Assert.Contains("study_reference", fields);
        Assert.Contains("fiscal_year", fields);
        Assert.Contains("max_value", fields);
    }

    [Fact]
    public void BenefitTest_UnknownPoint_IsRefused()
    {
        var command = new RecordBenefitTestCommand(Guid.NewGuid(), Verified: null, Description: null, [new BenefitCheckInput("other", Checked: null, EvidenceNote: null)]);

        var fields = new RecordBenefitTestCommandValidator().Validate(command).Errors.ConvertAll(e => e.PropertyName);

        Assert.Contains("verified", fields);
        Assert.Contains("checklist.0.key", fields);
        Assert.Contains("checklist.0.checked", fields);
    }

    [Theory]
    [InlineData("ACTIVE", true)]
    [InlineData("EXPIRED", false)]
    public void Status_OnlyActiveOrSuspended(string status, bool accepted) =>
        Assert.Equal(accepted, new ChangeAgreementStatusCommandValidator().Validate(new ChangeAgreementStatusCommand(Guid.NewGuid(), status)).IsValid);

    [Theory]
    [InlineData("a.pdf", 1, true)]
    [InlineData("a.exe", 1, false)]
    [InlineData("a.pdf", (20480 * 1024) + 1, false)]
    public void Contract_AcceptsOnlySmallDocuments(string name, int length, bool accepted)
    {
        var command = new AttachAgreementContractCommand(Guid.NewGuid(), new AgreementContractFile(name, "application/octet-stream", new byte[length]));

        Assert.Equal(accepted, new AttachAgreementContractCommandValidator().Validate(command).IsValid);
    }
}
