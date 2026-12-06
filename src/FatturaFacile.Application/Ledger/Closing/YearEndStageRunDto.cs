// <copyright file="YearEndStageRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The outcome of running a stage of the year-end closing workflow.
/// </summary>
/// <param name="AlreadyCompleted">Whether the stage was completed before: it is returned as recorded and nothing ran again.</param>
/// <param name="Stage">The stage.</param>
public sealed record YearEndStageRunDto(bool AlreadyCompleted, YearEndStageDto Stage);
