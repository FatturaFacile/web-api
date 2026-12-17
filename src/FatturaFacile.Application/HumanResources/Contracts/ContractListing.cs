// <copyright file="ContractListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>The grid columns of the contracts.</summary>
public static class ContractListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<EmploymentContract> Columns { get; } = new GridColumnMap<EmploymentContract>()
        .Add("id", x => x.Id)
        .Add("contract_number", x => x.ContractNumber)
        .Add("contract_type", x => x.ContractType)
        .Add("job_title", x => x.JobTitle)
        .Add("status", x => x.Status)
        .Add("is_active", x => x.IsActive)
        .Add("start_date", x => x.StartDate)
        .Add("end_date", x => x.EndDate);
}
