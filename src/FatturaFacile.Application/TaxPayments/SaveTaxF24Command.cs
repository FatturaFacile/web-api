// <copyright file="SaveTaxF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Creates a delegation, or changes an editable one; a header field that is empty keeps its value.</summary>
public sealed record SaveTaxF24Command : ICommand<TaxF24Dto>, ITransactionalRequest
{
    /// <summary>Gets the delegation to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the model layout.</summary>
    public string? ModelType { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? PaymentDueDate { get; init; }

    /// <summary>Gets the fiscal code.</summary>
    public string? TaxpayerFiscalCode { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public string? VatNumber { get; init; }

    /// <summary>Gets the taxpayer name.</summary>
    public string? TaxpayerName { get; init; }

    /// <summary>Gets the requested channel.</summary>
    public string? TransmissionChannel { get; init; }

    /// <summary>Gets the bank account.</summary>
    public Guid? BankAccountId { get; init; }

    /// <summary>Gets the lines; absent on a change keeps the stored ones.</summary>
    public Optional<IReadOnlyList<TaxF24LineInput>?> Lines { get; init; }
}
