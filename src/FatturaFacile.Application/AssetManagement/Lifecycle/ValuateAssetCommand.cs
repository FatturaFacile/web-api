// <copyright file="ValuateAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Revalues or impairs an asset (Laravel "ValuateAssetRequest").</summary>
public sealed record ValuateAssetCommand : ICommand<AssetValuationDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of valuation: revaluation or impairment.</summary>
    public Optional<string?> ValuationType { get; init; }

    /// <summary>Gets the fair value (two decimals).</summary>
    public Optional<decimal?> FairValue { get; init; }

    /// <summary>Gets the value in use (two decimals); the recoverable amount of an impairment is the higher of the two.</summary>
    public Optional<decimal?> ValueInUse { get; init; }

    /// <summary>Gets the date of the valuation; today when left out.</summary>
    public Optional<DateOnly?> ValuationDate { get; init; }

    /// <summary>Gets the appraiser (up to 150 characters).</summary>
    public Optional<string?> AppraiserName { get; init; }

    /// <summary>Gets the reason (up to 2000 characters).</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets a value indicating whether the valuation is posted to the ledger (the default).</summary>
    public Optional<bool?> AutoPostToGl { get; init; }

    /// <summary>Gets a value indicating whether an impairment is written down in the tax book too.</summary>
    public Optional<bool?> ApplyToTaxBook { get; init; }
}
