// <copyright file="ConvertPurchaseSuggestionsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ConvertPurchaseSuggestionsCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAtLeastOneId() =>
        Assert.Empty(await _harness.ValidateAsync(new ConvertPurchaseSuggestionsCommand([Guid.NewGuid()])));

    [Fact]
    public async Task Validate_RefusesMissingOrEmptyIds()
    {
        var missing = await _harness.ValidateAsync(new ConvertPurchaseSuggestionsCommand(null));
        var empty = await _harness.ValidateAsync(new ConvertPurchaseSuggestionsCommand([]));

        Assert.Equal("The suggestion ids field is required.", Assert.Single(missing["suggestion_ids"]));
        Assert.Equal("The suggestion ids field is required.", Assert.Single(empty["suggestion_ids"]));
    }
}
