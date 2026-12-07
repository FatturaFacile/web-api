// <copyright file="SaveConsolidationMemberCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveConsolidationMemberCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_AddsTheParentCompanyAsParentWithDefaults()
    {
        var group = _harness.AddGroup();

        var dto = await Handler().Handle(
            new SaveConsolidationMemberCommand(group.Id) { MemberTenantId = _harness.Parent.Id, OwnershipPercentage = 100m, ConsolidationMethod = "full" },
            CancellationToken.None);

        var member = Assert.Single(dto.Members!);
        Assert.Equal((_harness.Parent.Id, "Acme", "100.0000", "full", true, 0, "own_year", null), (member.MemberTenantId, member.Name, member.OwnershipPercentage, member.ConsolidationMethod, member.IsParent, member.FiscalYearOffsetMonths, member.ConsolidationBasis, member.TaxRate));
        Assert.Single(_harness.Members.Added);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AddsAnotherCompanyWithItsTerms()
    {
        var group = _harness.AddGroup();
        var holder = Guid.NewGuid();

        var dto = await Handler().Handle(
            new SaveConsolidationMemberCommand(group.Id)
            {
                MemberTenantId = _harness.Subsidiary.Id,
                OwnershipPercentage = 60m,
                ConsolidationMethod = "equity",
                HolderTenantId = holder,
                FiscalYearOffsetMonths = -3,
                ConsolidationBasis = "interim_twelve_months",
                TaxRate = 24m,
            },
            CancellationToken.None);

        var member = Assert.Single(dto.Members!);
        Assert.Equal((false, holder, -3, "interim_twelve_months", "24.0000", "equity"), (member.IsParent, member.HolderTenantId, member.FiscalYearOffsetMonths, member.ConsolidationBasis, member.TaxRate, member.ConsolidationMethod));
    }

    [Fact]
    public async Task Handle_ReplacesTheTermsOfAMember()
    {
        var group = _harness.AddGroup();
        var member = _harness.AddMember(group, _harness.Subsidiary, 100m);

        var dto = await Handler().Handle(
            new SaveConsolidationMemberCommand(group.Id, member.Id) { OwnershipPercentage = 51m, ConsolidationMethod = "proportional" },
            CancellationToken.None);

        Assert.Empty(_harness.Members.Added);
        Assert.Equal(("51.0000", "proportional"), (Assert.Single(dto.Members!).OwnershipPercentage, dto.Members![0].ConsolidationMethod));
        Assert.Equal(51m, member.OwnershipPercentage);
    }

    [Fact]
    public async Task Handle_FailsWhenTheGroupOrTheMemberDoesNotExist()
    {
        var group = _harness.AddGroup();
        var otherGroup = _harness.AddGroup("Other");
        var foreign = _harness.AddMember(otherGroup, _harness.Subsidiary);
        var terms = new SaveConsolidationMemberCommand(Guid.NewGuid()) { OwnershipPercentage = 10m, ConsolidationMethod = "full" };

        var noGroup = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(terms, CancellationToken.None));
        var noMember = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(terms with { GroupId = group.Id, MemberId = Guid.NewGuid() }, CancellationToken.None));
        var wrongGroup = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(terms with { GroupId = group.Id, MemberId = foreign.Id }, CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, noGroup.Code);
        Assert.Equal(ConsolidationErrors.MemberNotFound, noMember.Code);
        Assert.Equal(ConsolidationErrors.MemberNotFound, wrongGroup.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private SaveConsolidationMemberCommandHandler Handler() => new(_harness.Store, _harness.Members, _harness.Directory, _harness.UnitOfWork.Object);
}
