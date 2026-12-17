// <copyright file="MpsImportResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>The outcome of a demand import.</summary>
/// <param name="Import">The import figures.</param>
/// <param name="Recalculation">The recalculation, when asked.</param>
public sealed record MpsImportResultDto(MpsImportSummaryDto Import, MpsRecalculationDto? Recalculation);
