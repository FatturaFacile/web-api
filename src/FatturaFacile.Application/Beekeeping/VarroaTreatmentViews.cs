// <copyright file="VarroaTreatmentViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Builds the views of the veterinary register.
/// </summary>
public static class VarroaTreatmentViews
{
    /// <summary>Builds the view of a treatment.</summary>
    /// <param name="treatment">The treatment.</param>
    /// <param name="apiary">The treated apiary.</param>
    /// <param name="today">The current day.</param>
    /// <returns>The view.</returns>
    public static VarroaTreatmentDto Create(VarroaTreatment treatment, Apiary? apiary, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(treatment);
        return new VarroaTreatmentDto(
            treatment.Id,
            treatment.ApiaryId,
            treatment.WholeApiary,
            treatment.TreatmentDate,
            treatment.TreatmentEndDate,
            treatment.Product,
            treatment.ActiveSubstance,
            treatment.CommercialName,
            treatment.DrugBatch,
            treatment.PrescriptionRef,
            treatment.Veterinarian,
            treatment.Dosage,
            treatment.ApplicationMethod,
            treatment.WithdrawalDays,
            treatment.WithdrawalEndDate,
            treatment.TreatmentDate <= today && today < treatment.WithdrawalEndDate,
            treatment.Notes,
            BeekeepingJson.ReadStrings(treatment.HiveIdsJson),
            apiary is null ? null : new HiveApiaryDto(apiary.Id, apiary.Code, apiary.Name));
    }
}
