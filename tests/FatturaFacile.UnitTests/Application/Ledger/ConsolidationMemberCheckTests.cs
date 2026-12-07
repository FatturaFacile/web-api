// <copyright file="ConsolidationMemberCheckTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationMemberCheckTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task IsMemberOrGroupMissingAsync_AcceptsAMemberOfTheGroup()
    {
        var group = _harness.AddGroup();
        _ = _harness.AddMember(group, _harness.Subsidiary);

        Assert.True(await _harness.MemberCheck.IsMemberOrGroupMissingAsync(group.Id, _harness.Subsidiary.Id, CancellationToken.None));
    }

    [Fact]
    public async Task IsMemberOrGroupMissingAsync_RejectsATenantThatIsNotInTheGroup()
    {
        var group = _harness.AddGroup();
        _ = _harness.AddMember(group, _harness.Parent);

        Assert.False(await _harness.MemberCheck.IsMemberOrGroupMissingAsync(group.Id, _harness.Subsidiary.Id, CancellationToken.None));
        Assert.False(await _harness.MemberCheck.IsMemberOrGroupMissingAsync(group.Id, tenantId: null, CancellationToken.None));
    }

    [Fact]
    public async Task IsMemberOrGroupMissingAsync_AcceptsAnUnknownGroupSoTheHandlerAnswers404()
    {
        var other = _harness.AddGroup("Other");
        _ = _harness.AddMember(other, _harness.Parent);

        Assert.True(await _harness.MemberCheck.IsMemberOrGroupMissingAsync(Guid.NewGuid(), _harness.Outsider.Id, CancellationToken.None));
    }

    [Fact]
    public async Task IsMemberOrGroupMissingAsync_DoesNotCountTheMembershipOfAnotherGroup()
    {
        var group = _harness.AddGroup();
        var other = _harness.AddGroup("Other");
        _ = _harness.AddMember(other, _harness.Subsidiary);

        Assert.False(await _harness.MemberCheck.IsMemberOrGroupMissingAsync(group.Id, _harness.Subsidiary.Id, CancellationToken.None));
    }
}
