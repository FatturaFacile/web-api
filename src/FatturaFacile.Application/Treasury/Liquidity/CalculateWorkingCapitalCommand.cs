// <copyright file="CalculateWorkingCapitalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Calculates the working capital of the tenant at a day and stores it (one metric per day, recalculated each time). The values are the raw
/// query strings, so the validator can answer like the Laravel request validation.
/// </summary>
/// <param name="MetricDate">The day (yyyy-MM-dd), today when left out.</param>
/// <param name="CompanyId">The company to record on the metric, if any.</param>
public sealed record CalculateWorkingCapitalCommand(string? MetricDate, string? CompanyId) : ICommand<WorkingCapitalDto>, ITransactionalRequest;
