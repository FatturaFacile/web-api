// <copyright file="SaveQuoteApprovalTierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Creates (no identifier) or updates an approval tier. The fields that were not sent are left as they are on update.
/// </summary>
/// <param name="Id">The tier to update, or null to create.</param>
public sealed record SaveQuoteApprovalTierCommand(Guid? Id = null) : ICommand<QuoteApprovalTierDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the level.
    /// </summary>
    public Optional<int?> Level { get; init; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the role that decides the level.
    /// </summary>
    public Optional<string?> ApproverRole { get; init; }

    /// <summary>
    /// Gets the highest line discount percentage allowed without the level.
    /// </summary>
    public Optional<decimal?> MaxLineDiscountPercent { get; init; }

    /// <summary>
    /// Gets the highest global discount percentage allowed without the level.
    /// </summary>
    public Optional<decimal?> MaxGlobalDiscountPercent { get; init; }

    /// <summary>
    /// Gets the lowest margin percentage allowed without the level.
    /// </summary>
    public Optional<decimal?> MinMarginPercent { get; init; }

    /// <summary>
    /// Gets a value indicating whether the tier is active.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}
