// <copyright file="ComputeFxExposureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>Computes and stores the currency exposure at a day.</summary>
/// <param name="AsOfDate">The day, today when left out.</param>
/// <param name="CompanyId">The company the positions are asked for.</param>
public sealed record ComputeFxExposureCommand(string? AsOfDate, string? CompanyId) : ICommand<IReadOnlyDictionary<string, FxPositionDto>>, ITransactionalRequest;
