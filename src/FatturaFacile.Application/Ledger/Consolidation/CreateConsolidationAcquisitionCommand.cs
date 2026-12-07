// <copyright file="CreateConsolidationAcquisitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Records the acquisition of a member by the group, with its fair value adjustments (Laravel "ConsolidationInputController@storeAcquisition").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record CreateConsolidationAcquisitionCommand(Guid GroupId) : ICommand<ConsolidationAcquisitionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the acquired member (a member of the group).
    /// </summary>
    public Guid? MemberTenantId { get; init; }

    /// <summary>
    /// Gets the date of the acquisition.
    /// </summary>
    public DateOnly? AcquisitionDate { get; init; }

    /// <summary>
    /// Gets the cost with at most four decimals.
    /// </summary>
    public decimal? Cost { get; init; }

    /// <summary>
    /// Gets the net assets at the date with at most four decimals.
    /// </summary>
    public decimal? NetAssetsAtAcquisition { get; init; }

    /// <summary>
    /// Gets the share acquired, above 0 and up to 100 percent with at most four decimals.
    /// </summary>
    public decimal? AcquiredPercentage { get; init; }

    /// <summary>
    /// Gets the future charges provided for, above 0 with at most four decimals.
    /// </summary>
    public decimal? ExpectedFutureCharges { get; init; }

    /// <summary>
    /// Gets the years of the release of the provision, from 1 to 100 (required with the charges).
    /// </summary>
    public int? ProvisionReleaseYears { get; init; }

    /// <summary>
    /// Gets the currency of the amounts, three letters.
    /// </summary>
    public string? InputCurrency { get; init; }

    /// <summary>
    /// Gets a value indicating whether deferred taxes are recognised on the fair value adjustments.
    /// </summary>
    public bool? RecogniseDeferredTax { get; init; }

    /// <summary>
    /// Gets the rate of the deferred taxes, from 0 to 100 percent with at most four decimals.
    /// </summary>
    public decimal? DeferredTaxRate { get; init; }

    /// <summary>
    /// Gets the fair value adjustments (at most 200).
    /// </summary>
    public IReadOnlyList<ConsolidationFairValueInput>? FairValueAdjustments { get; init; }
}
