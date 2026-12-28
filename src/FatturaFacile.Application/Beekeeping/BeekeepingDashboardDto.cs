// <copyright file="BeekeepingDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The overview figures.
/// </summary>
/// <param name="Apiaries">The active apiaries.</param>
/// <param name="Hives">The live hives that are not nuclei.</param>
/// <param name="Nuclei">The live nuclei.</param>
/// <param name="OrphanedHives">The colonies without a laying queen.</param>
/// <param name="ActiveWithdrawals">The treatments in withdrawal today.</param>
/// <param name="BatchesInMaturation">The batches without a moisture reading.</param>
public sealed record BeekeepingDashboardDto(
    int Apiaries,
    int Hives,
    int Nuclei,
    int OrphanedHives,
    int ActiveWithdrawals,
    int BatchesInMaturation);
