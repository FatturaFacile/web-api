// <copyright file="SwissVatFlowStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// One step of the filing flow of a Swiss VAT return.
/// </summary>
/// <param name="Key">The step: "calculate", "bezugsteuer_review", "quadratura", "export_xml", "validate", "finalize" or "submit".</param>
/// <param name="Status">"done" or "pending".</param>
public sealed record SwissVatFlowStepDto(string Key, string Status);
