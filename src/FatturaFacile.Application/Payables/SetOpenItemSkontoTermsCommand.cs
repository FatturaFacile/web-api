// <copyright file="SetOpenItemSkontoTermsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Sets or clears the cash discount terms of one document, overriding the supplier terms: both fields null remove the override.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record SetOpenItemSkontoTermsCommand(Guid ItemId) : ICommand<OpenItemDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the discount percentage.
    /// </summary>
    public Optional<decimal?> SkontoPercentage { get; init; }

    /// <summary>
    /// Gets the days within which the discount applies.
    /// </summary>
    public Optional<int?> SkontoDays { get; init; }
}
