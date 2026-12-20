// <copyright file="PayrollTariffSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The withholding tax tariff rows of a canton and a validity date.</summary>
/// <param name="Canton">The canton.</param>
/// <param name="ValidFrom">The first day the tariff is valid.</param>
/// <param name="TariffCodes">The number of tariff codes.</param>
/// <param name="Rows">The number of rows.</param>
public sealed record PayrollTariffSummaryDto(string Canton, DateOnly ValidFrom, int TariffCodes, int Rows);
