// <copyright file="ContractChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Writes the fields the contract commands share onto a contract.</summary>
public static class ContractChanges
{
    /// <summary>Applies the sent fields; a field that was left out keeps its value.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(EmploymentContract contract, ContractNoticeFields fields)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(fields);
        contract.JobTitle = fields.JobTitle.Or(fallback: null) ?? contract.JobTitle;
        contract.EndDate = fields.EndDate.Or(contract.EndDate);
        contract.ProbationEndDate = fields.ProbationEndDate.Or(contract.ProbationEndDate);
        contract.CollectiveAgreement = fields.CollectiveAgreement.Or(contract.CollectiveAgreement);
        contract.LevelCode = fields.LevelCode.Or(contract.LevelCode);
        contract.Notes = fields.Notes.Or(contract.Notes);
        if (fields.Terms.HasValue)
        {
            contract.Terms = fields.Terms.Value is { ValueKind: not JsonValueKind.Null } terms ? terms.GetRawText() : null;
        }

        contract.NoticePeriodValue = fields.NoticePeriodValue.Or(contract.NoticePeriodValue);
        contract.NoticePeriodUnit = fields.NoticePeriodUnit.Or(contract.NoticePeriodUnit);
        contract.NoticePeriodEmployerValue = fields.NoticePeriodEmployerValue.Or(contract.NoticePeriodEmployerValue);
        contract.NoticePeriodEmployerUnit = fields.NoticePeriodEmployerUnit.Or(contract.NoticePeriodEmployerUnit);
        contract.NoticePeriodEmployeeValue = fields.NoticePeriodEmployeeValue.Or(contract.NoticePeriodEmployeeValue);
        contract.NoticePeriodEmployeeUnit = fields.NoticePeriodEmployeeUnit.Or(contract.NoticePeriodEmployeeUnit);
        contract.NoticePeriodBasis = fields.NoticePeriodBasis.Or(contract.NoticePeriodBasis);
        contract.InstallmentsPerYear = fields.InstallmentsPerYear.Or(fallback: null) ?? contract.InstallmentsPerYear;
    }

    /// <summary>Applies the sent fields of a salary component.</summary>
    /// <param name="component">The component.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(ContractSalaryComponent component, SalaryComponentFields fields)
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentNullException.ThrowIfNull(fields);
        component.WageTypeCode = fields.WageTypeCode.Or(fallback: null) ?? component.WageTypeCode;
        component.Description = fields.Description.Or(fallback: null) ?? component.Description;
        component.Amount = fields.Amount.Or(fallback: null) ?? component.Amount;
        component.Frequency = fields.Frequency.Or(fallback: null) ?? component.Frequency;
        component.ValidFrom = fields.ValidFrom.Or(fallback: null) ?? component.ValidFrom;
        component.ValidTo = fields.ValidTo.Or(component.ValidTo);
    }
}
