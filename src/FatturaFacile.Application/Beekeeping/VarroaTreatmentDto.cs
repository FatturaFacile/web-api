// <copyright file="VarroaTreatmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A treatment of the veterinary register.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ApiaryId">The apiary.</param>
/// <param name="WholeApiary">Whether every hive is treated.</param>
/// <param name="TreatmentDate">The treatment date.</param>
/// <param name="TreatmentEndDate">The date the treatment ended.</param>
/// <param name="Product">The product code.</param>
/// <param name="ActiveSubstance">The active substance.</param>
/// <param name="CommercialName">The commercial name.</param>
/// <param name="DrugBatch">The drug batch.</param>
/// <param name="PrescriptionRef">The prescription reference.</param>
/// <param name="Veterinarian">The veterinarian.</param>
/// <param name="Dosage">The dosage.</param>
/// <param name="ApplicationMethod">The application method.</param>
/// <param name="WithdrawalDays">The withdrawal period in days.</param>
/// <param name="WithdrawalEndDate">The first date after the withdrawal.</param>
/// <param name="WithdrawalActive">Whether the withdrawal covers today.</param>
/// <param name="Notes">Free notes.</param>
/// <param name="HiveIds">The treated hives when not the whole apiary.</param>
/// <param name="Apiary">The apiary summary.</param>
public sealed record VarroaTreatmentDto(
    Guid Id,
    Guid ApiaryId,
    bool WholeApiary,
    DateOnly TreatmentDate,
    DateOnly? TreatmentEndDate,
    string Product,
    string ActiveSubstance,
    string? CommercialName,
    string? DrugBatch,
    string? PrescriptionRef,
    string? Veterinarian,
    string? Dosage,
    string? ApplicationMethod,
    int WithdrawalDays,
    DateOnly WithdrawalEndDate,
    bool WithdrawalActive,
    string? Notes,
    IReadOnlyList<string> HiveIds,
    HiveApiaryDto? Apiary);
