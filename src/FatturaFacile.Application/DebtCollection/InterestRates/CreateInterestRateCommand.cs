// <copyright file="CreateInterestRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Adds an interest rate period of the company.</summary>
public sealed record CreateInterestRateCommand : InterestRateFields, ICommand<InterestRateDto>, ITransactionalRequest;
