// <copyright file="CreateCustomsImportBillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Records an import customs bill; the import VAT is computed when not given.</summary>
public sealed record CreateCustomsImportBillCommand : ICommand<CustomsImportBillDto>, ITransactionalRequest
{
    /// <summary>Gets the number.</summary>
    public Optional<string?> BillNumber { get; init; }

    /// <summary>Gets the date.</summary>
    public Optional<DateOnly?> BillDate { get; init; }

    /// <summary>Gets the customs declaration.</summary>
    public Optional<Guid?> DeclarationId { get; init; }

    /// <summary>Gets the supplier invoice of the customs broker.</summary>
    public Optional<Guid?> PassiveInvoiceId { get; init; }

    /// <summary>Gets the reference of the broker invoice.</summary>
    public Optional<string?> BrokerInvoiceReference { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the customs value.</summary>
    public Optional<decimal?> CustomsValue { get; init; }

    /// <summary>Gets the duty.</summary>
    public Optional<decimal?> DutyAmount { get; init; }

    /// <summary>Gets the ancillary costs.</summary>
    public Optional<decimal?> AncillaryCosts { get; init; }

    /// <summary>Gets the import VAT rate.</summary>
    public Optional<decimal?> VatRate { get; init; }

    /// <summary>Gets the import VAT.</summary>
    public Optional<decimal?> ImportVatAmount { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
