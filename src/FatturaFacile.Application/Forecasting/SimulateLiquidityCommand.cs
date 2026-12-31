// <copyright file="SimulateLiquidityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Projects the daily cash balance.</summary>
/// <param name="HorizonDays">91 or 365.</param>
/// <param name="Preview">Whether the run is computed without being stored.</param>
/// <param name="WhatIf">The overrides.</param>
public sealed record SimulateLiquidityCommand(int? HorizonDays, bool? Preview, WhatIfDto? WhatIf) : ICommand<LiquidityRunDto>, ITransactionalRequest;
