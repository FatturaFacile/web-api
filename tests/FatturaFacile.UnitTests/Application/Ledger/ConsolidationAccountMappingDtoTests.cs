// <copyright file="ConsolidationAccountMappingDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationAccountMappingDtoTests
{
    [Fact]
    public void From_CopiesTheMapping()
    {
        var mapping = new ConsolidationAccountMapping(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "1000", "Cash");

        var dto = ConsolidationAccountMappingDto.From(mapping);

        Assert.Equal((mapping.Id, mapping.GroupId, mapping.MemberTenantId, mapping.AccountId, "1000", "Cash"), (dto.Id, dto.GroupId, dto.MemberTenantId, dto.AccountId, dto.GroupAccountCode, dto.GroupAccountName));
    }

    [Fact]
    public void From_RejectsANullMapping() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationAccountMappingDto.From(null!));
}
