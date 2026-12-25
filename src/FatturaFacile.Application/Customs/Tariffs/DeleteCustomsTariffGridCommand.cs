// <copyright file="DeleteCustomsTariffGridCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Deletes a tariff grid and its rates.</summary>
/// <param name="Id">The grid.</param>
public sealed record DeleteCustomsTariffGridCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
