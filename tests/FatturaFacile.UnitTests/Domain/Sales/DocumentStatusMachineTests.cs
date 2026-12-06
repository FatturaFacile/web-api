// <copyright file="DocumentStatusMachineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DocumentStatusMachineTests
{
    private static readonly DocumentStatusMachine Machine = new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        ["a"] = ["b", "c"],
        ["b"] = ["c"],
        ["c"] = [],
    });

    [Fact]
    public void Constructor_NullTable_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new DocumentStatusMachine(null!));

    [Fact]
    public void Statuses_ListTheVocabularyInDeclarationOrder() =>
        Assert.Equal(["a", "b", "c"], Machine.Statuses);

    [Theory]
    [InlineData("a", true)]
    [InlineData("c", true)]
    [InlineData("z", false)]
    [InlineData(null, false)]
    public void IsKnown_ChecksTheVocabulary(string? status, bool expected) =>
        Assert.Equal(expected, Machine.IsKnown(status));

    [Theory]
    [InlineData("a", "b", true)]
    [InlineData("a", "c", true)]
    [InlineData("b", "c", true)]
    [InlineData("b", "a", false)]
    [InlineData("c", "a", false)]
    [InlineData("a", "a", true)]
    [InlineData("c", "c", true)]
    [InlineData("a", "z", false)]
    [InlineData("z", "z", false)]
    [InlineData("z", "a", false)]
    [InlineData(null, "a", false)]
    public void Allows_FollowsTheTableAndAlwaysAllowsStayingInAKnownStatus(string? from, string to, bool expected) =>
        Assert.Equal(expected, Machine.Allows(from, to));

    [Theory]
    [InlineData("a", false)]
    [InlineData("c", true)]
    [InlineData("z", false)]
    public void IsFinal_IsTrueOnlyForAKnownStatusWithoutTargets(string status, bool expected) =>
        Assert.Equal(expected, Machine.IsFinal(status));
}
