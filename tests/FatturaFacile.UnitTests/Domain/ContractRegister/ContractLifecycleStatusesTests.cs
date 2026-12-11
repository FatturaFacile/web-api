// <copyright file="ContractLifecycleStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;

namespace FatturaFacile.UnitTests.Domain.ContractRegister;

public sealed class ContractLifecycleStatusesTests
{
    [Theory]
    [InlineData("draft", "draft")]
    [InlineData("review", "review")]
    [InlineData("active", "active")]
    [InlineData("renewal", "renewal")]
    [InlineData("expired", "expired")]
    [InlineData("terminated", "terminated")]
    [InlineData("pending_approval", "review")]
    [InlineData("cancelled", "terminated")]
    [InlineData("closed", null)]
    [InlineData("suspended", null)]
    [InlineData(null, null)]
    public void FromStored_MapsTheLegacyValues_AndRejectsWhatIsOutsideTheLifecycle(string? stored, string? expected) =>
        Assert.Equal(expected, ContractLifecycleStatuses.FromStored(stored));

    [Theory]
    [InlineData("draft", "review,active")]
    [InlineData("review", "draft,active")]
    [InlineData("active", "renewal,expired,terminated")]
    [InlineData("renewal", "active,expired,terminated")]
    [InlineData("expired", "renewal,active")]
    [InlineData("terminated", "")]
    [InlineData(null, "")]
    [InlineData("frozen", "")]
    public void Next_ListsTheMovesAllowedFromAStatus(string? status, string expected) =>
        Assert.Equal(expected, string.Join(',', ContractLifecycleStatuses.Next(status)));

    [Theory]
    [InlineData("active", true)]
    [InlineData("renewal", true)]
    [InlineData("draft", false)]
    [InlineData("expired", false)]
    [InlineData(null, false)]
    public void IsInForce_IsTrueForActiveAndRenewalOnly(string? status, bool expected) =>
        Assert.Equal(expected, ContractLifecycleStatuses.IsInForce(status));

    [Fact]
    public void All_ListsTheSixStatuses() => Assert.Equal(6, ContractLifecycleStatuses.All.Count);
}
