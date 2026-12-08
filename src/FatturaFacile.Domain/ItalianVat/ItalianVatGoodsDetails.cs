// <copyright file="ItalianVatGoodsDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// What a movement of third-party goods records.
/// </summary>
/// <param name="MovementType">The movement type.</param>
/// <param name="ContactId">The owner of the goods.</param>
/// <param name="Description">The description of the goods.</param>
/// <param name="Quantity">The quantity (three decimals).</param>
/// <param name="Value">The value (two decimals).</param>
/// <param name="Unit">The unit of measure.</param>
/// <param name="DocumentNumber">The number of the accompanying document.</param>
/// <param name="DocumentDate">The date of the accompanying document.</param>
/// <param name="Notes">The notes.</param>
public sealed record ItalianVatGoodsDetails(
    string MovementType,
    Guid ContactId,
    string Description,
    decimal Quantity,
    decimal Value = 0m,
    string Unit = "pz",
    string? DocumentNumber = null,
    DateOnly? DocumentDate = null,
    string? Notes = null);
