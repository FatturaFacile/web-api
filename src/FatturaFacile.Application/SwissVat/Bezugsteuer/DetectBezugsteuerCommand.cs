// <copyright file="DetectBezugsteuerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Looks for reverse-charge services among the supplier invoices of a period ("POST /api/v1/swiss-vat/bezugsteuer/detect").
/// </summary>
public sealed record DetectBezugsteuerCommand : ICommand<IReadOnlyList<SwissVatBezugsteuerDto>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly? PeriodFrom { get; init; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly? PeriodTo { get; init; }
}
