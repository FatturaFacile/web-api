// <copyright file="RegisterVarroaTreatmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Registers a treatment and derives the end of its withdrawal period.
/// </summary>
/// <param name="ApiaryId">The apiary.</param>
/// <param name="WholeApiary">Whether every hive is treated.</param>
/// <param name="HiveIds">The treated hives.</param>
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
/// <param name="WithdrawalDays">The withdrawal days overriding the default of the product.</param>
/// <param name="Notes">Free notes.</param>
public sealed record RegisterVarroaTreatmentCommand(
    Guid? ApiaryId,
    bool? WholeApiary,
    IReadOnlyList<Guid?>? HiveIds,
    DateOnly? TreatmentDate,
    DateOnly? TreatmentEndDate,
    string? Product,
    string? ActiveSubstance,
    string? CommercialName,
    string? DrugBatch,
    string? PrescriptionRef,
    string? Veterinarian,
    string? Dosage,
    string? ApplicationMethod,
    int? WithdrawalDays,
    string? Notes) : ICommand<VarroaTreatmentDto>;
