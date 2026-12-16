// <copyright file="DisposalFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The fields of a disposal and of its preview (Laravel "DisposeAssetRequest").</summary>
public abstract record DisposalFields
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of disposal: sale, scrap, retirement, donation or theft_loss.</summary>
    public Optional<string?> DisposalType { get; init; }

    /// <summary>Gets the percentage of the asset disposed of (above 0, at most 100, four decimals); 100 when left out.</summary>
    public Optional<decimal?> DisposedPercentage { get; init; }

    /// <summary>Gets the proceeds (two decimals).</summary>
    public Optional<decimal?> ProceedsAmount { get; init; }

    /// <summary>Gets the costs of the disposal (two decimals).</summary>
    public Optional<decimal?> DisposalCosts { get; init; }

    /// <summary>Gets the date of the disposal; today when left out.</summary>
    public Optional<DateOnly?> DisposalDate { get; init; }

    /// <summary>Gets the buyer.</summary>
    public Optional<Guid?> BuyerContactId { get; init; }

    /// <summary>Gets the sales invoice of the sale.</summary>
    public Optional<Guid?> SalesInvoiceId { get; init; }

    /// <summary>Gets the number of the disposal document (up to 100 characters).</summary>
    public Optional<string?> DisposalDocumentNumber { get; init; }

    /// <summary>Gets the years the taxable gain is spread over (1 to 5).</summary>
    public Optional<int?> FiscalGainSpreadYears { get; init; }

    /// <summary>Gets the reason (up to 2000 characters).</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets a value indicating whether the disposal is posted to the ledger (the default).</summary>
    public Optional<bool?> AutoPostToGl { get; init; }
}
