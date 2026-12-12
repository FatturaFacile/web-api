// <copyright file="EvaluateCashForecastDeficitsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Evaluates the funding deficit of a stored cash forecast from its lines and stores the totals on it. Laravel serves it as a GET: the
/// result depends only on the lines, so repeating it changes nothing.
/// </summary>
/// <param name="ForecastId">The forecast.</param>
public sealed record EvaluateCashForecastDeficitsCommand(Guid ForecastId) : ICommand<CashForecastDeficitDto>, ITransactionalRequest;
