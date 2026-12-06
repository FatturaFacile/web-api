// <copyright file="SaveDataBreachIncidentCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Privacy.Governance.Breaches;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class SaveDataBreachIncidentCommandValidatorTests
{
    private static readonly SaveDataBreachIncidentCommandValidator Validator = new();

    [Fact]
    public void Create_WithoutTheRequiredFields_ReportsThem()
    {
        var result = Validator.Validate(new SaveDataBreachIncidentCommand());

        Assert.Equal(["jurisdiction", "risk_to_rights_and_freedoms", "severity", "title"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The title field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public void Update_WithoutFields_IsValid_ButAPresentBlankRequiredFieldIsNot()
    {
        Assert.True(Validator.Validate(new SaveDataBreachIncidentCommand { Id = Guid.NewGuid() }).IsValid);

        var result = Validator.Validate(new SaveDataBreachIncidentCommand { Id = Guid.NewGuid(), Title = new Optional<string?>(value: null), Severity = new Optional<string?>(value: null) });

        Assert.Equal(["severity", "title"], Fields(result));
    }

    [Fact]
    public void UnknownChoices_AreRefused()
    {
        var result = Validator.Validate(Valid() with
        {
            Jurisdiction = Opt.S("nowhere"),
            Severity = Opt.S("tiny"),
            RiskToRightsAndFreedoms = Opt.S("never"),
            Status = Opt.S("limbo"),
        });

        Assert.Equal(["jurisdiction", "risk_to_rights_and_freedoms", "severity", "status"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected jurisdiction is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public void NullStatus_IsIgnored() =>
        Assert.True(Validator.Validate(Valid() with { Status = new Optional<string?>(value: null) }).IsValid);

    [Fact]
    public void TooLongTextsAndNegativeCounts_AreRefused()
    {
        var result = Validator.Validate(Valid() with
        {
            Title = Opt.S(new string('t', 256)),
            Description = Opt.S(new string('d', 10_001)),
            ContainmentMeasures = Opt.S(new string('c', 10_001)),
            RemediationPlan = Opt.S(new string('r', 10_001)),
            AuthorityReferenceNumber = Opt.S(new string('a', 121)),
            AffectedSubjectsCount = new Optional<int?>(-1),
            AffectedDataCategories = new Optional<IReadOnlyList<string>?>([new string('x', 121)]),
        });

        Assert.Equal(["affected_data_categories", "affected_subjects_count", "authority_reference_number", "containment_measures", "description", "remediation_plan", "title"], Fields(result));
    }

    [Fact]
    public void ValuesAtTheLimits_AreValid() =>
        Assert.True(Validator.Validate(Valid() with
        {
            Title = Opt.S(new string('t', 255)),
            Description = Opt.S(new string('d', 10_000)),
            AffectedSubjectsCount = new Optional<int?>(0),
            AffectedDataCategories = new Optional<IReadOnlyList<string>?>([new string('x', 120)]),
        }).IsValid);

    [Fact]
    public void Create_WithTheRequiredFields_IsValid() => Assert.True(Validator.Validate(Valid()).IsValid);

    private static SaveDataBreachIncidentCommand Valid() => new()
    {
        Title = Opt.S("Lost laptop"),
        Jurisdiction = Opt.S(BreachJurisdictions.BothChIt),
        Severity = Opt.S(BreachSeverities.High),
        RiskToRightsAndFreedoms = Opt.S(BreachRisks.Likely),
    };

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
