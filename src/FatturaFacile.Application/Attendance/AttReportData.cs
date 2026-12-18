// <copyright file="AttReportData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The evaluated days a report is built from and the employees they belong to.</summary>
/// <param name="Days">The days, by employee name and date.</param>
/// <param name="People">The employees by person.</param>
/// <param name="Scope">The people of the department filter, null without one.</param>
public sealed record AttReportData(IReadOnlyList<AttReportDay> Days, IReadOnlyDictionary<Guid, AttEmployeeDto> People, IReadOnlyCollection<Guid>? Scope)
{
    /// <summary>Reads the name of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <returns>The name, empty when unknown.</returns>
    public string NameOf(Guid userId) => People.TryGetValue(userId, out var found) ? found.FullName : string.Empty;

    /// <summary>Reads the employee number of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <returns>The number, empty when unknown.</returns>
    public string NumberOf(Guid userId) => People.TryGetValue(userId, out var found) ? found.EmployeeNumber : string.Empty;
}
