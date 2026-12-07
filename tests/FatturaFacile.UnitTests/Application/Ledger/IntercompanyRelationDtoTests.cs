// <copyright file="IntercompanyRelationDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class IntercompanyRelationDtoTests
{
    [Fact]
    public void From_CopiesTheRelationWithItsMappings()
    {
        var relation = new IntercompanyRelation(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        relation.Describe(0.5m, "eur", "Text");
        var mapping = new IntercompanyAccountMapping(relation.Id, "revenue_cost", Guid.NewGuid(), null);

        var dto = IntercompanyRelationDto.From(relation, [mapping]);

        Assert.Equal((relation.Id, relation.GroupId, relation.EntityATenantId, relation.EntityBTenantId), (dto.Id, dto.GroupId, dto.EntityATenantId, dto.EntityBTenantId));
        Assert.Equal(("0.5000", "EUR", "Text"), (dto.ToleranceAmount, dto.Currency, dto.Description));
        Assert.Equal(mapping.Id, Assert.Single(dto.Mappings!).Id);
    }

    [Fact]
    public void From_LeavesTheMappingsOutWhenTheyAreNotLoaded() =>
        Assert.Null(IntercompanyRelationDto.From(new IntercompanyRelation(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()), mappings: null).Mappings);

    [Fact]
    public void From_RejectsANullRelation() =>
        Assert.Throws<ArgumentNullException>(() => IntercompanyRelationDto.From(null!, mappings: null));
}
