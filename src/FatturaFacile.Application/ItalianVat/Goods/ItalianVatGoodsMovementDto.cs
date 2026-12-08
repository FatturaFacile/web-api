// <copyright file="ItalianVatGoodsMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// A movement of third-party goods (Laravel "ThirdPartyGoodsMovementResource").
/// </summary>
/// <param name="Id">The movement.</param>
/// <param name="SectionId">The sectional.</param>
/// <param name="Year">The register year.</param>
/// <param name="ProtocolNumber">The progressive protocol number.</param>
/// <param name="MovementDate">The date.</param>
/// <param name="MovementType">"received", "returned", "processed" or "sold".</param>
/// <param name="ContactId">The owner of the goods.</param>
/// <param name="Description">The description.</param>
/// <param name="Unit">The unit.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Value">The value.</param>
/// <param name="DocumentNumber">The accompanying document.</param>
/// <param name="DocumentDate">Its date.</param>
/// <param name="PrintId">The definitive print that locks the movement.</param>
/// <param name="Notes">The notes.</param>
public sealed record ItalianVatGoodsMovementDto(
    Guid Id,
    Guid SectionId,
    int Year,
    int ProtocolNumber,
    DateOnly MovementDate,
    string MovementType,
    Guid ContactId,
    string Description,
    string Unit,
    [property: FixedScaleDecimal(3)] decimal Quantity,
    [property: FixedScaleDecimal(2)] decimal Value,
    string? DocumentNumber,
    DateOnly? DocumentDate,
    Guid? PrintId,
    string? Notes);
