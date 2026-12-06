// <copyright file="ContractVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class ContractVocabularyTests
{
    [Theory]
    [InlineData("draft", true)]
    [InlineData("active", true)]
    [InlineData("suspended", true)]
    [InlineData("expired", true)]
    [InlineData("closed", true)]
    [InlineData("terminated", true)]
    [InlineData("Active", false)]
    [InlineData("gone", false)]
    [InlineData(null, false)]
    public void ContractStatuses_AcceptTheSixLaravelValuesOnly(string? status, bool expected) =>
        Assert.Equal(expected, SupplierContractStatuses.IsValid(status));

    [Theory]
    [InlineData("framework", true)]
    [InlineData("service_level", true)]
    [InlineData("standard", true)]
    [InlineData("blanket", true)]
    [InlineData("Framework", false)]
    [InlineData("fixed_price", false)]
    [InlineData(null, false)]
    public void ContractTypes_AcceptTheFourLaravelValuesOnly(string? type, bool expected) =>
        Assert.Equal(expected, SupplierContractTypes.IsValid(type));

    [Theory]
    [InlineData("role", true)]
    [InlineData("user", true)]
    [InlineData("group", false)]
    [InlineData("Role", false)]
    [InlineData(null, false)]
    public void ApproverTypes_AcceptRoleAndUserOnly(string? type, bool expected) =>
        Assert.Equal(expected, ApproverTypes.IsValid(type));

    [Fact]
    public void TheListsExposeEveryValue()
    {
        Assert.Equal(6, SupplierContractStatuses.All.Count);
        Assert.Equal(4, SupplierContractTypes.All.Count);
    }
}
