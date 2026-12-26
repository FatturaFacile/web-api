// <copyright file="KpiPerson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>An employee as the HR indicators see one.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Number">The employee number.</param>
/// <param name="FullName">The name.</param>
/// <param name="CompanyId">The legal entity.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="DepartmentId">The department.</param>
/// <param name="TeamId">The team.</param>
/// <param name="FteRatio">The full time equivalent.</param>
/// <param name="HireDate">The hire date.</param>
/// <param name="TerminationDate">The termination date.</param>
/// <param name="Status">The employment status.</param>
public sealed record KpiPerson(Guid Id, string Number, string FullName, Guid? CompanyId, Guid? CostCenterId, Guid? DepartmentId, Guid? TeamId, decimal FteRatio, DateOnly HireDate, DateOnly? TerminationDate, string Status)
{
    /// <summary>Tells whether the person is employed at a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when employed.</returns>
    public bool EmployedOn(DateOnly day) => HireDate <= day && (TerminationDate is null || TerminationDate > day);
}
