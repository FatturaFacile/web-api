// <copyright file="RecordReturnCreditNoteCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RecordReturnCreditNoteCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAnEmptyBodyAReferenceAndAKnownDocument()
    {
        var order = _harness.AddFulfilmentOrder();
        var document = _harness.AddSupplierDocument(order.SupplierId);

        Assert.Empty(await Validate(new CreditNoteInput()));
        Assert.Empty(await Validate(new CreditNoteInput { CreditNoteReference = new string('r', CreditNoteInput.ReferenceMaxLength) }));
        Assert.Empty(await Validate(new CreditNoteInput { PassiveInvoiceId = document.Id }));
    }

    [Fact]
    public async Task Validate_RefusesADocumentOfAnotherTenant()
    {
        var errors = await Validate(new CreditNoteInput { PassiveInvoiceId = Guid.NewGuid() });

        Assert.Equal(["passive_invoice_id"], errors.Keys);
    }

    [Fact]
    public async Task Validate_RefusesAReferenceBeyondTheLimit()
    {
        var errors = await Validate(new CreditNoteInput { CreditNoteReference = new string('r', CreditNoteInput.ReferenceMaxLength + 1) });

        Assert.Equal(["credit_note_reference"], errors.Keys);
    }

    private Task<IReadOnlyDictionary<string, string[]>> Validate(CreditNoteInput input) =>
        _harness.ValidateAsync(new RecordReturnCreditNoteCommand(Guid.NewGuid(), input));
}
