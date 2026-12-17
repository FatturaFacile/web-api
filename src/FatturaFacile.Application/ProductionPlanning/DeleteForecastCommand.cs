// <copyright file="DeleteForecastCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Deletes a forecast.</summary>
/// <param name="Id">The forecast.</param>
public sealed record DeleteForecastCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
