// <copyright file="PortalServiceReportLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Line item of a customer portal service report.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="Description">The line description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitOfMeasure">The unit of measure, if any.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="LineTotal">The line total.</param>
public sealed record PortalServiceReportLineDto(
    Guid Id,
    string Description,
    decimal Quantity,
    string? UnitOfMeasure,
    decimal UnitPrice,
    decimal LineTotal);
