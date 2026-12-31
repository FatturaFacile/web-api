// <copyright file="RetailReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The takings of a session against the fiscal side.</summary>
/// <param name="DocumentedGross">The gross of the commercial documents of its sales, net of corrections.</param>
/// <param name="UndocumentedGross">The takings, less its returns, without a document.</param>
/// <param name="DocumentsCount">The sale documents.</param>
/// <param name="CorrispettiviDayClosed">True when the business day is closed.</param>
/// <param name="CorrispettiviTotalGross">The daily takings of the business day.</param>
/// <param name="CorrispettiviGatewayStatus">The transmission states of the day.</param>
public sealed record RetailReconciliationDto(
    decimal DocumentedGross,
    decimal UndocumentedGross,
    int DocumentsCount,
    bool CorrispettiviDayClosed,
    decimal CorrispettiviTotalGross,
    IReadOnlyList<string> CorrispettiviGatewayStatus);
