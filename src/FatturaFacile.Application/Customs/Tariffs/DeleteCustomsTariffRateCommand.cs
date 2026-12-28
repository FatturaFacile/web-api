// <copyright file="DeleteCustomsTariffRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Deletes a rate of a tariff grid.</summary>
/// <param name="Id">The grid.</param>
/// <param name="RateId">The rate.</param>
public sealed record DeleteCustomsTariffRateCommand(Guid Id, Guid RateId) : ICommand<Unit>, ITransactionalRequest;
