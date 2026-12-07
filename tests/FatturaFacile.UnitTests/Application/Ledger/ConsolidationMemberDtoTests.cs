// <copyright file="ConsolidationMemberDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationMemberDtoTests
{
    [Fact]
    public void From_FormatsThePercentagesWithFourDecimals()
    {
        var holder = Guid.NewGuid();
        var member = new ConsolidationMember(Guid.NewGuid(), Guid.NewGuid(), 60m, "equity");
        member.MarkParent(parent: true);
        member.Reconfigure(60m, "equity", holder, -2, "interim_twelve_months", 24m);

        var dto = ConsolidationMemberDto.From(member, "Name");

        Assert.Equal((member.Id, member.MemberTenantId, "Name", "60.0000", "equity"), (dto.Id, dto.MemberTenantId, dto.Name, dto.OwnershipPercentage, dto.ConsolidationMethod));
        Assert.Equal((true, (Guid?)holder, -2, "24.0000", "interim_twelve_months"), (dto.IsParent, dto.HolderTenantId, dto.FiscalYearOffsetMonths, dto.TaxRate, dto.ConsolidationBasis));
    }

    [Fact]
    public void From_LeavesTheOptionalValuesEmpty()
    {
        var dto = ConsolidationMemberDto.From(new ConsolidationMember(Guid.NewGuid(), Guid.NewGuid(), 100m, "full"), name: null);

        Assert.Null(dto.Name);
        Assert.Null(dto.TaxRate);
        Assert.Null(dto.HolderTenantId);
        Assert.False(dto.IsParent);
    }

    [Fact]
    public void From_RejectsANullMember() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationMemberDto.From(null!, "x"));
}
