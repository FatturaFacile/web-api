// <copyright file="DispatchProcurementOrderCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DispatchProcurementOrderCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(PurchaseOrderDispatchChannels.Pdf, null)]
    [InlineData(PurchaseOrderDispatchChannels.Email, "buyer@acme.test")]
    [InlineData(PurchaseOrderDispatchChannels.Edi, "EDI-1")]
    [InlineData(PurchaseOrderDispatchChannels.Peppol, "0088:123")]
    public async Task Validate_AcceptsEveryKnownChannel(string channel, string? recipient)
    {
        var errors = await Validate(channel, recipient);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Validate_RequiresTheChannel(string? channel)
    {
        var errors = await Validate(channel, null);

        Assert.Equal(["The channel field is required."], errors["channel"]);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownChannel()
    {
        var errors = await Validate("fax", null);

        Assert.Equal(["The selected channel is invalid."], errors["channel"]);
    }

    [Fact]
    public async Task Validate_AcceptsARecipientAtTheMaximumLength()
    {
        var errors = await Validate(PurchaseOrderDispatchChannels.Email, new string('r', 190));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsARecipientOfMoreThanOneHundredNinetyCharacters()
    {
        var errors = await Validate(PurchaseOrderDispatchChannels.Email, new string('r', 191));

        Assert.Equal(["The recipient field must not be greater than 190 characters."], errors["recipient"]);
    }

    private Task<IReadOnlyDictionary<string, string[]>> Validate(string? channel, string? recipient) =>
        _harness.ValidateAsync(new DispatchProcurementOrderCommand(Guid.NewGuid(), new DispatchOrderInput { Channel = channel, Recipient = recipient }));
}
