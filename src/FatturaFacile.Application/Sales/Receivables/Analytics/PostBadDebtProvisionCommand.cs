// <copyright file="PostBadDebtProvisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Books the adjustment of the bad debt provision (Laravel "BadDebtProvisionPostingService::post"). The user must manage the
/// credit of the tenant.
/// </summary>
public sealed record PostBadDebtProvisionCommand : ICommand<ProvisionPostResultDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the day the provision is calculated on; today when it is absent or null.
    /// </summary>
    public Optional<DateOnly?> AsOf { get; init; }

    /// <summary>
    /// Gets the currency; the default currency of the tenant when it is absent or null.
    /// </summary>
    public Optional<string?> Currency { get; init; }
}
