// <copyright file="AssociationMinutesAndNetworkTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MeetingMinutes;
using FatturaFacile.Application.Associations.Memberships;
using FatturaFacile.Application.Associations.Network;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Tests of the rules of minutes, renewals and affiliations.</summary>
public sealed class AssociationMinutesAndNetworkTests
{
    /// <summary>The number carries the year and a sequence of four digits.</summary>
    [Fact]
    public void Number_IsPadded() => Assert.Equal("VRB2030-0007", MinutesRules.Number(2030, 7));

    /// <summary>Only draft minutes can change.</summary>
    [Fact]
    public void EnsureDraft_RefusesApprovedMinutes()
    {
        MinutesRules.EnsureDraft(new AssociationMinutes());

        _ = Assert.Throws<ConflictException>(() => MinutesRules.EnsureDraft(new AssociationMinutes { Status = MinutesRules.Approved }));
    }

    /// <summary>Changes, distribution, renewal, reason and affiliation code are checked.</summary>
    [Fact]
    public void Validators_CheckTheInput()
    {
        Assert.True(new UpdateMinutesCommandValidator().Validate(new UpdateMinutesCommand(Guid.NewGuid(), Title: null, Body: null)).IsValid);
        Assert.False(new UpdateMinutesCommandValidator().Validate(new UpdateMinutesCommand(Guid.NewGuid(), string.Empty, Body: null)).IsValid);
        Assert.False(new DistributeMinutesCommandValidator().Validate(new DistributeMinutesCommand(Guid.NewGuid(), "letter", "selected", MemberIds: null)).IsValid);
        Assert.True(new DistributeMinutesCommandValidator().Validate(new DistributeMinutesCommand(Guid.NewGuid(), "email", "all", MemberIds: null)).IsValid);
        Assert.False(new RenewMembershipCommandValidator().Validate(new RenewMembershipCommand(Guid.NewGuid(), new MembershipRenewalFields("x", "y", Activate: null))).IsValid);
        Assert.False(new EndMembershipCommandValidator().Validate(new EndMembershipCommand(Guid.NewGuid(), Cease: true, new string('x', 501))).IsValid);
        Assert.False(new RequestAffiliationCommandValidator().Validate(new RequestAffiliationCommand("short")).IsValid);
        Assert.True(new RequestAffiliationCommandValidator().Validate(new RequestAffiliationCommand(new string('a', 32))).IsValid);
    }
}
