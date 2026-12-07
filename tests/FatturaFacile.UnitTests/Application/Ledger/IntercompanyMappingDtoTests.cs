// <copyright file="IntercompanyMappingDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class IntercompanyMappingDtoTests
{
    [Fact]
    public void From_CopiesTheMapping()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var mapping = new IntercompanyAccountMapping(Guid.NewGuid(), "revenue_cost", a, b);

        var dto = IntercompanyMappingDto.From(mapping);

        Assert.Equal((mapping.Id, "revenue_cost", a, (Guid?)b), (dto.Id, dto.MappingType, dto.AccountAId, dto.AccountBId));
    }

    [Fact]
    public void From_RejectsANullMapping() =>
        Assert.Throws<ArgumentNullException>(() => IntercompanyMappingDto.From(null!));
}
