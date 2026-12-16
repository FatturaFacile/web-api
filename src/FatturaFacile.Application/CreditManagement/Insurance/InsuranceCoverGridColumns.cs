// <copyright file="InsuranceCoverGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>The grid columns of the insurance covers.</summary>
public static class InsuranceCoverGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditInsuranceCover> Map { get; } = new GridColumnMap<CreditInsuranceCover>()
        .Add("id", e => e.Id)
        .Add("policy_id", e => e.PolicyId)
        .Add("customer_id", e => e.CustomerId)
        .Add("insured_limit", e => e.InsuredLimit)
        .Add("status", e => e.Status)
        .Add("expires_on", e => e.ExpiresOn)
        .Add("created_at", e => e.CreatedAt);
}
