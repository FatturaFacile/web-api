// <copyright file="RfqPortalLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A line to quote in the bidding portal view.
/// </summary>
/// <param name="Id">The RFQ line.</param>
/// <param name="LineNumber">The line number.</param>
/// <param name="ItemCode">The item code.</param>
/// <param name="Description">The description.</param>
/// <param name="TechnicalSpecifications">The technical specifications.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="RequestedDeliveryDate">The day the buyer wants the goods.</param>
public sealed record RfqPortalLineDto(
    Guid Id,
    int LineNumber,
    string? ItemCode,
    string Description,
    string? TechnicalSpecifications,
    string Quantity,
    string UnitOfMeasure,
    DateOnly? RequestedDeliveryDate);
