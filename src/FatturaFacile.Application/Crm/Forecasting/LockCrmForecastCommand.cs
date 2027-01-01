// <copyright file="LockCrmForecastCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Freezes a forecast.</summary>
/// <param name="Id">The forecast.</param>
public sealed record LockCrmForecastCommand(Guid Id) : ICommand<CrmForecastDto>, ITransactionalRequest;
