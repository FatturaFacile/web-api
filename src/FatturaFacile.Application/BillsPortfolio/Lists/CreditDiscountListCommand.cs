// <copyright file="CreditDiscountListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Records the bank credit of a discount or SBF list.</summary>
public sealed record CreditDiscountListCommand : ICommand<DiscountListDto>, ITransactionalRequest
{
    /// <summary>Gets the list.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the date of the credit, today when missing.</summary>
    public Optional<DateOnly?> CreditedAt { get; init; }
}
