// <copyright file="DeleteInterestRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Deletes an interest rate period of the company.</summary>
/// <param name="Id">The rate.</param>
public sealed record DeleteInterestRateCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
