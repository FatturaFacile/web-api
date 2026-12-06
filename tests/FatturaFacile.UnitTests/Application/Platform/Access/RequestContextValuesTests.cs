// <copyright file="RequestContextValuesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class RequestContextValuesTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("null")]
    [InlineData(" Undefined ")]
    [InlineData("DEFAULT")]
    public void NormalizeNullish_NullishTokens_ReturnNull(string? value) =>
        Assert.Null(RequestContextValues.NormalizeNullish(value));

    [Fact]
    public void NormalizeNullish_RealValue_IsTrimmed() =>
        Assert.Equal("abc", RequestContextValues.NormalizeNullish("  abc "));

    [Fact]
    public void Parameter_BuildsSingleEntryDictionary()
    {
        var parameters = RequestContextValues.Parameter("tenant_id", 42);

        Assert.Equal(42, Assert.Single(parameters).Value);
        Assert.True(parameters.ContainsKey("tenant_id"));
    }
}
