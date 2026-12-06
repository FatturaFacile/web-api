// <copyright file="RequestMethodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class RequestMethodsTests
{
    [Theory]
    [InlineData("GET", true)]
    [InlineData("get", true)]
    [InlineData("HEAD", true)]
    [InlineData("OPTIONS", true)]
    [InlineData("TRACE", true)]
    [InlineData("POST", false)]
    [InlineData("PUT", false)]
    [InlineData("DELETE", false)]
    [InlineData("SEND", false)]
    [InlineData(null, false)]
    public void IsSafe_RecognizesReadOnlyMethods(string? method, bool expected) =>
        Assert.Equal(expected, RequestMethods.IsSafe(method));
}
