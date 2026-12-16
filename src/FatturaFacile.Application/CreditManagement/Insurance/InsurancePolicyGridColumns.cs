// <copyright file="InsurancePolicyGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>The grid columns of the credit insurance policies.</summary>
public static class InsurancePolicyGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditInsurancePolicy> Map { get; } = new GridColumnMap<CreditInsurancePolicy>()
        .Add("id", e => e.Id)
        .Add("insurer", e => e.Insurer)
        .Add("policy_number", e => e.PolicyNumber)
        .Add("starts_on", e => e.StartsOn)
        .Add("ends_on", e => e.EndsOn)
        .Add("status", e => e.Status);
}
