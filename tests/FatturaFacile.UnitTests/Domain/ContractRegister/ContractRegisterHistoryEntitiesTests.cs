// <copyright file="ContractRegisterHistoryEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;

namespace FatturaFacile.UnitTests.Domain.ContractRegister;

public sealed class ContractRegisterHistoryEntitiesTests
{
    [Fact]
    public void AStatusChange_KeepsWhatWasChanged_AndTheCompany()
    {
        var contract = Guid.NewGuid();
        var user = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var change = new ContractStatusChange("supplier", contract, "draft", "active", "Signed", user);

        change.AssignTenant(tenant);

        Assert.Equal(("supplier", contract, "draft", "active", "Signed", user, tenant), (change.ContractKind, change.ContractId, change.FromStatus, change.ToStatus, change.Reason, change.ChangedBy, change.TenantId));
    }

    [Fact]
    public void AStatusChange_RefusesAnEmptyTarget_AndALongReason()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() => new ContractStatusChange("supplier", Guid.NewGuid(), null, " ", null, null));
        _ = Assert.ThrowsAny<ArgumentException>(() => new ContractStatusChange("supplier", Guid.NewGuid(), null, "active", new string('r', ContractStatusChange.ReasonMaxLength + 1), null));
    }

    [Fact]
    public void ARenewal_KeepsBothEndDates()
    {
        var contract = Guid.NewGuid();
        var renewal = new ContractRenewal("supplier", contract, new DateOnly(2027, 1, 1), new DateOnly(2028, 1, 1), ContractRenewal.ManualMode, renewedBy: null);

        renewal.AssignTenant(Guid.NewGuid());

        Assert.Equal((contract, new DateOnly(2027, 1, 1), new DateOnly(2028, 1, 1), "manual"), (renewal.ContractId, renewal.PreviousEndDate, renewal.NewEndDate, renewal.Mode));
        Assert.Null(renewal.RenewedBy);
        _ = Assert.ThrowsAny<ArgumentException>(() => new ContractRenewal("supplier", contract, new DateOnly(2027, 1, 1), new DateOnly(2028, 1, 1), " ", null));
    }

    [Fact]
    public void AParty_KeepsItsDetails_AndRefusesUnknownTypesAndRoles()
    {
        var contract = Guid.NewGuid();
        var party = new ContractParty("supplier", contract, ContractPartyTypes.External, null, "witness", new ContractPartyDetails("Jane", "jane@example.com", "Notes"));

        party.AssignTenant(Guid.NewGuid());

        Assert.Equal((ContractPartyTypes.External, "witness", "Jane", "jane@example.com", "Notes"), (party.PartyType, party.Role, party.Name, party.Email, party.Notes));
        Assert.Null(party.PartyId);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractParty("supplier", contract, "robot", null, "witness", new ContractPartyDetails("x", null, null)));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractParty("supplier", contract, ContractPartyTypes.User, Guid.NewGuid(), "boss", new ContractPartyDetails(null, null, null)));
        _ = Assert.Throws<ArgumentNullException>(() => new ContractParty("supplier", contract, ContractPartyTypes.User, Guid.NewGuid(), "other", null!));
    }
}
