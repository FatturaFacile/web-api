// <copyright file="SbcRulesAndValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BoundedContext;
using FatturaFacile.Application.Sales.BoundedContext.Commissions;
using FatturaFacile.Application.Sales.BoundedContext.Leads;
using FatturaFacile.Application.Sales.BoundedContext.Surveys;
using FatturaFacile.Application.Sales.BoundedContext.Tenders;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.BoundedContext;

public sealed class SbcRulesAndValidatorsTests
{
    [Fact]
    public void Messages_FollowTheLaravelWording()
    {
        Assert.Equal("The agent name field is required.", SbcRules.Required("agent_name"));
        Assert.Equal("The base field must be at least 0.", SbcRules.AtLeast("base", "0"));
        Assert.Equal("The base field must not be greater than 100.", SbcRules.AtMost("base", "100"));
        Assert.Equal("The name field must not be greater than 5 characters.", SbcRules.TooLong("name", 5));
        Assert.Equal("The country field must be 2 characters.", SbcRules.ExactSize("country", 2));
        Assert.Equal("The selected kind is invalid.", SbcRules.Selected("kind"));
        Assert.Equal("The signer email field must be a valid email address.", SbcRules.Email("signer_email"));
        Assert.Equal("lines.3", SbcRules.Indexed("lines", 3));
        Assert.Throws<ArgumentNullException>(() => SbcRules.Required(null!));
    }

    [Fact]
    public async Task Lead_RequiresAFullNameWithinTheLimit()
    {
        var validator = new CaptureLeadCommandValidator();

        var valid = await validator.ValidateAsync(new CaptureLeadCommand { FullName = Set<string?>("Ada") });
        var missing = await validator.ValidateAsync(new CaptureLeadCommand());
        var tooLong = await validator.ValidateAsync(new CaptureLeadCommand { FullName = Set<string?>(new string('x', 161)) });

        Assert.True(valid.IsValid);
        Assert.Equal(["full_name"], Fields(missing));
        Assert.Equal(["full_name"], Fields(tooLong));
    }

    [Fact]
    public async Task Commission_ChecksTheChoicesAndTheNumber()
    {
        var validator = new CalculateCommissionCommandValidator();

        var valid = await validator.ValidateAsync(new CalculateCommissionCommand
        {
            AgentName = Set<string?>("Rita"),
            AgentJurisdiction = Set<string?>("IT"),
            AccrualBasis = Set<string?>("invoiced"),
            CommissionableBase = Set<decimal?>(10m),
        });
        var invalid = await validator.ValidateAsync(new CalculateCommissionCommand
        {
            AgentName = Set<string?>("Rita"),
            AgentJurisdiction = Set<string?>("FR"),
            AccrualBasis = Set<string?>("someday"),
            CommissionableBase = Set<decimal?>(-1m),
        });
        var empty = await validator.ValidateAsync(new CalculateCommissionCommand());

        Assert.True(valid.IsValid);
        Assert.Equal(["accrual_basis", "agent_jurisdiction", "commissionable_base"], Fields(invalid));
        Assert.Equal(["accrual_basis", "agent_jurisdiction", "agent_name", "commissionable_base"], Fields(empty));
    }

    [Fact]
    public async Task Survey_BoundsTheScores()
    {
        var validator = new RecordPostDeliverySurveyCommandValidator();

        var valid = await validator.ValidateAsync(new RecordPostDeliverySurveyCommand { NpsScore = Set<int?>(10), CsatScore = Set<int?>(1) });
        var invalid = await validator.ValidateAsync(new RecordPostDeliverySurveyCommand { NpsScore = Set<int?>(11), CsatScore = Set<int?>(0) });

        Assert.True(valid.IsValid);
        Assert.Equal(["csat_score", "nps_score"], Fields(invalid));
    }

    [Fact]
    public async Task Tender_RequiresItsFieldsAndAKnownFramework()
    {
        var validator = new StorePublicPrivateTenderCommandValidator();

        var empty = await validator.ValidateAsync(new StorePublicPrivateTenderCommand());
        var unknown = await validator.ValidateAsync(new StorePublicPrivateTenderCommand
        {
            Title = Set<string?>("T"),
            ProcurementFramework = Set<string?>("nope"),
            ContractingAuthority = Set<string?>("City"),
            BidAmount = Set<decimal?>(1m),
        });

        Assert.Equal(["bid_amount", "contracting_authority", "procurement_framework", "title"], Fields(empty));
        Assert.Equal(["procurement_framework"], Fields(unknown));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
