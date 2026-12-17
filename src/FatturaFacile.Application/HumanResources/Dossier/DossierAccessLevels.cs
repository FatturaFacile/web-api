// <copyright file="DossierAccessLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Access levels of a dossier.</summary>
public static class DossierAccessLevels
{
    /// <summary>Only the public fields.</summary>
    public const string None = "none";

    /// <summary>Team manager.</summary>
    public const string Team = "manager_team";

    /// <summary>The employee on their own dossier.</summary>
    public const string Self = "ess_self";

    /// <summary>Human resources with access to sensitive data.</summary>
    public const string Sensitive = "hr_sensitive";
}
