// <copyright file="DossierViewerExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Access rules of a viewer.</summary>
public static class DossierViewerExtensions
{
    /// <summary>Resolves the access level of a viewer on an employee.</summary>
    /// <param name="viewer">The viewer.</param>
    /// <param name="employee">The employee.</param>
    /// <returns>The access level.</returns>
    public static string LevelFor(this DossierViewer viewer, Employee employee)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        ArgumentNullException.ThrowIfNull(employee);
        if (viewer.Sensitive)
        {
            return DossierAccessLevels.Sensitive;
        }

        var others = viewer.Team ? DossierAccessLevels.Team : DossierAccessLevels.None;
        return viewer.UserId is not null && employee.UserId == viewer.UserId ? DossierAccessLevels.Self : others;
    }

    /// <summary>Tells whether the level shows the identifiers and the pay.</summary>
    /// <param name="level">The access level.</param>
    /// <returns>True for human resources and the employee.</returns>
    public static bool ShowsPersonalData(string level) =>
        string.Equals(level, DossierAccessLevels.Sensitive, StringComparison.Ordinal) || string.Equals(level, DossierAccessLevels.Self, StringComparison.Ordinal);
}
