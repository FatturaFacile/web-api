// <copyright file="ConsignmentDashboardAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The open goods of an agreement.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="PartnerName">The partner name.</param>
/// <param name="Direction">The direction.</param>
/// <param name="Value">The value.</param>
/// <param name="OpenQty">The open quantity.</param>
/// <param name="NearestDeadlineDate">The nearest deadline.</param>
public sealed record ConsignmentDashboardAgreementDto(
    Guid AgreementId,
    string? PartnerName,
    string Direction,
    decimal Value,
    decimal OpenQty,
    DateOnly? NearestDeadlineDate);
