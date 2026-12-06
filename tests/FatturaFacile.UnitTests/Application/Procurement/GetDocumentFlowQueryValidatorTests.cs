// <copyright file="GetDocumentFlowQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.DocumentFlow;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetDocumentFlowQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsEveryEntryType()
    {
        foreach (var type in DocumentFlowTypes.Entry)
        {
            Assert.Empty(await _harness.ValidateAsync(new GetDocumentFlowQuery(type, Guid.NewGuid())));
        }
    }

    [Theory]
    [InlineData("framework_agreement")]
    [InlineData("invoice")]
    [InlineData("")]
    public async Task Validate_RejectsATypeThatCannotStartAFlow(string type)
    {
        var errors = await _harness.ValidateAsync(new GetDocumentFlowQuery(type, Guid.NewGuid()));

        Assert.Equal("Unsupported document type for the document flow.", Assert.Single(errors["procurement"]));
    }

    [Fact]
    public void IsEntry_IsFalseForNull() => Assert.False(DocumentFlowTypes.IsEntry(null));
}
