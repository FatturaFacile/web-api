// <copyright file="AssociationFeeCampaignValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.FeeCampaigns;
using FatturaFacile.Application.Associations.Funds;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validation rules of the fee campaigns and the funds.</summary>
public sealed class AssociationFeeCampaignValidationTests
{
    /// <summary>A campaign needs a name, ordered dates and a known channel.</summary>
    /// <param name="name">The name.</param>
    /// <param name="due">The days between billing and due.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="valid">The expected outcome.</param>
    [Theory]
    [InlineData("Fees", 0, null, true)]
    [InlineData("Fees", 30, "manual", true)]
    [InlineData("", 0, null, false)]
    [InlineData("Fees", -1, null, false)]
    [InlineData("Fees", 0, "cheque", false)]
    public void Campaign_IsValidated(string name, int due, string? channel, bool valid)
    {
        var billing = new DateOnly(2026, 1, 10);
        var command = new CreateFeeCampaignCommand(2026, name, billing, billing.AddDays(due), channel, IncludeOpenAmountDonationSlip: false, MembershipTypeIds: null);

        Assert.Equal(valid, new CreateFeeCampaignCommandValidator().Validate(command).IsValid);
    }

    /// <summary>A preview needs a year and a due date.</summary>
    [Fact]
    public void Preview_IsValidated()
    {
        var validator = new PreviewFeeCampaignQueryValidator();
        var due = new DateOnly(2026, 3, 1);

        Assert.True(validator.Validate(new PreviewFeeCampaignQuery(2026, due, MembershipTypeIds: null)).IsValid);
        Assert.False(validator.Validate(new PreviewFeeCampaignQuery(FiscalYear: null, due, MembershipTypeIds: null)).IsValid);
        Assert.False(validator.Validate(new PreviewFeeCampaignQuery(2026, DueDate: null, MembershipTypeIds: null)).IsValid);
        Assert.False(validator.Validate(new PreviewFeeCampaignQuery(2026, due, [.. Enumerable.Range(0, 101).Select(_ => Guid.NewGuid())])).IsValid);
    }

    /// <summary>Each jurisdiction has its channels.</summary>
    [Fact]
    public void Channels_DependOnTheJurisdiction()
    {
        Assert.Equal(["swiss_qr_bill", "manual"], FeeCampaignChannels.AllowedFor("CH"));
        Assert.Equal("sepa_sdd", FeeCampaignChannels.AllowedFor("IT")[0]);
    }

    /// <summary>A fund needs a plain code, a known type and a storable target.</summary>
    /// <param name="code">The code.</param>
    /// <param name="type">The type.</param>
    /// <param name="target">The target.</param>
    /// <param name="valid">The expected outcome.</param>
    [Theory]
    [InlineData("ROOF.1", "board_designated", "10.50", true)]
    [InlineData("RO OF", "board_designated", "10", false)]
    [InlineData("ROOF", "other", "10", false)]
    [InlineData("ROOF", "unrestricted", "-1", false)]
    [InlineData("ROOF", "unrestricted", "1.234", false)]
    public void Fund_IsValidated(string code, string type, string target, bool valid)
    {
        var command = new CreateFundCommand(code, "Roof", type, Description: null, decimal.Parse(target, CultureInfo.InvariantCulture), StartsOn: null, EndsOn: null, IsActive: null);

        Assert.Equal(valid, new CreateFundCommandValidator().Validate(command).IsValid);
    }

    /// <summary>A change validates only what was sent; a movement needs a positive amount and a past day.</summary>
    [Fact]
    public void ChangesAndMovements_AreValidated()
    {
        var update = new UpdateFundCommandValidator();
        var nothing = new UpdateFundCommand(Guid.NewGuid(), default, default, default, default, default, default, default, IsActive: null);

        Assert.True(update.Validate(nothing).IsValid);
        Assert.False(update.Validate(nothing with { Name = new Optional<string?>(null) }).IsValid);

        var movement = new RecordFundMovementCommandValidator(TimeProvider.System);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var valid = new RecordFundMovementCommand(Guid.NewGuid(), "inflow", 1m, today, "Opening");

        Assert.True(movement.Validate(valid).IsValid);
        Assert.False(movement.Validate(valid with { Amount = 0m }).IsValid);
        Assert.False(movement.Validate(valid with { Direction = "sideways" }).IsValid);
        Assert.False(movement.Validate(valid with { MovedOn = today.AddDays(2) }).IsValid);
        Assert.False(new GetFundBalancesQueryValidator().Validate(new GetFundBalancesQuery(1)).IsValid);
    }
}
