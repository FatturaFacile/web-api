// <copyright file="GroupConsolidationMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.GroupConsolidation;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the mappings and of the group chart of accounts.</summary>
public sealed class GroupConsolidationMappingProfileTests
{
    /// <summary>Every member is mapped or ignored.</summary>
    [Fact]
    public void Configuration_IsValid() => Configuration().AssertConfigurationIsValid();

    /// <summary>Amounts are written as decimal strings and a node without company is external.</summary>
    [Fact]
    public void Map_Node_WritesDecimalStrings()
    {
        var dto = Configuration().CreateMapper().Map<NodeDto>(new OwnershipNode { DirectOwnershipPct = 60m });

        Assert.Equal("60.0000", dto.DirectOwnershipPct);
        Assert.True(dto.IsExternal);
        Assert.False(dto.HasPackage);
    }

    /// <summary>The accounts are unique and use known sections.</summary>
    [Fact]
    public void Chart_IsConsistent()
    {
        var accounts = GroupChartOfAccounts.Accounts;

        Assert.Equal(accounts.Count, accounts.Select(a => a.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.All(accounts, a => Assert.Contains(a.Section, GroupConsolidationVocabulary.Sections));
        Assert.All(accounts, a => Assert.Contains(a.Nature, GroupConsolidationVocabulary.Natures));
    }

    private static MapperConfiguration Configuration() =>
        new(cfg => cfg.AddProfile<GroupConsolidationMappingProfile>(), NullLoggerFactory.Instance);
}
