// <copyright file="CheckedRmaLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// A requested line that passed the eligibility rules, with what the source line says about it.
/// </summary>
/// <param name="Source">The source document the line belongs to.</param>
/// <param name="SourceLine">The line of the source document.</param>
/// <param name="Request">The line as requested.</param>
/// <param name="LotOrSerialId">The stock lot or serial record found for the line.</param>
/// <param name="SupplierId">The supplier of the lot.</param>
public sealed record CheckedRmaLine(RmaSource Source, RmaSourceLine SourceLine, RmaRequestedLine Request, Guid? LotOrSerialId, Guid? SupplierId);
