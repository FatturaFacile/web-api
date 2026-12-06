// <copyright file="StoreGdoRebateAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.GdoRebates;

/// <summary>
/// Calculates a GDO rebate agreement and its monthly accrual ("POST /api/v1/sales-bounded-context/gdo-rebates").
/// </summary>
public sealed record StoreGdoRebateAgreementCommand : ICommand<SbcGdoRebateAgreementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the agreement code.
    /// </summary>
    public Optional<string?> AgreementCode { get; init; }

    /// <summary>
    /// Gets the GDO chain name (required).
    /// </summary>
    public Optional<string?> GdoChainName { get; init; }

    /// <summary>
    /// Gets the contract year.
    /// </summary>
    public Optional<int?> ContractYear { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the tier brackets.
    /// </summary>
    public Optional<JsonElement?> TierBrackets { get; init; }

    /// <summary>
    /// Gets the sell in volume amount (required).
    /// </summary>
    public Optional<decimal?> SellInVolumeAmount { get; init; }

    /// <summary>
    /// Gets the sell out promo contribution.
    /// </summary>
    public Optional<decimal?> SellOutPromoContribution { get; init; }

    /// <summary>
    /// Gets the accrued months count.
    /// </summary>
    public Optional<int?> AccruedMonthsCount { get; init; }
}
