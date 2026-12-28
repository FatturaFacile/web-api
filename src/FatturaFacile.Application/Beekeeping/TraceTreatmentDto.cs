// <copyright file="TraceTreatmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// One of the last treatments of an apiary before a harvest.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Product">The veterinary product.</param>
/// <param name="TreatmentDate">The treatment date.</param>
/// <param name="WithdrawalEndDate">The first date after the withdrawal.</param>
/// <param name="DrugBatch">The drug batch.</param>
/// <param name="WithdrawalRespected">Whether the harvest followed the withdrawal.</param>
public sealed record TraceTreatmentDto(
    Guid Id,
    string Product,
    DateOnly TreatmentDate,
    DateOnly WithdrawalEndDate,
    string? DrugBatch,
    bool WithdrawalRespected);
