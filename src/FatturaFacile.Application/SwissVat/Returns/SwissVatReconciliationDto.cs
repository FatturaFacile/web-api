// <copyright file="SwissVatReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The AFC box reconciliation and quadratura report of a return.
/// </summary>
/// <param name="ReturnId">The return.</param>
/// <param name="PeriodLabel">The period.</param>
/// <param name="AccountingMethod">The accounting method.</param>
/// <param name="QuadraturaPassed">Whether no blocking check failed.</param>
/// <param name="QuadraturaReport">The stored quadratura report.</param>
/// <param name="BoxSchedule">The AFC boxes.</param>
/// <param name="ReconciliationLines">The stored source lines.</param>
public sealed record SwissVatReconciliationDto(
    Guid ReturnId,
    string PeriodLabel,
    string AccountingMethod,
    bool QuadraturaPassed,
    JsonElement QuadraturaReport,
    IReadOnlyList<SwissVatBoxLineDto> BoxSchedule,
    JsonElement ReconciliationLines);
