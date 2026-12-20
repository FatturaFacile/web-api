// <copyright file="PayrollTariffImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The result of the import of a withholding tax tariff file.</summary>
/// <param name="Imported">The number of tariff rows imported.</param>
public sealed record PayrollTariffImportDto(int Imported);
