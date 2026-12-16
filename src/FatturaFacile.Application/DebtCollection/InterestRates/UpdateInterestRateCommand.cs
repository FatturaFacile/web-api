// <copyright file="UpdateInterestRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Replaces an interest rate period of the company.</summary>
public sealed record UpdateInterestRateCommand : InterestRateFields, ICommand<InterestRateDto>, ITransactionalRequest
{
    /// <summary>Gets the rate.</summary>
    public Guid Id { get; init; }
}
