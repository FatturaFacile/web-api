// <copyright file="ImproveAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Records a capitalized improvement of an asset (Laravel "RecordAssetImprovementRequest").</summary>
public sealed record ImproveAssetCommand : ICommand<AssetImprovementDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the capitalized amount (greater than zero, two decimals).</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the description (up to 500 characters).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the date of the improvement; today when left out.</summary>
    public Optional<DateOnly?> ImprovementDate { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the supplier invoice.</summary>
    public Optional<Guid?> PurchaseInvoiceId { get; init; }

    /// <summary>Gets the number of the supplier invoice (up to 100 characters).</summary>
    public Optional<string?> PurchaseInvoiceNumber { get; init; }

    /// <summary>Gets the months the improvement adds to the useful life (0 to 600).</summary>
    public Optional<int?> ExtendsUsefulLifeMonths { get; init; }

    /// <summary>Gets a value indicating whether the tax book takes the improvement too (the default).</summary>
    public Optional<bool?> AffectsTaxBook { get; init; }

    /// <summary>Gets a value indicating whether the improvement is posted to the ledger (the default).</summary>
    public Optional<bool?> AutoPostToGl { get; init; }
}
