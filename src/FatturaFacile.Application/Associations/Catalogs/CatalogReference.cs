// <copyright file="CatalogReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The records a catalog field can point at.</summary>
public enum CatalogReference
{
    /// <summary>A registry type.</summary>
    RegistryType = 0,

    /// <summary>A fee plan.</summary>
    FeePlan = 1,

    /// <summary>A ledger account.</summary>
    LedgerAccount = 2,

    /// <summary>A cost center.</summary>
    CostCenter = 3,

    /// <summary>A contact.</summary>
    Contact = 4,

    /// <summary>A sales invoice.</summary>
    Invoice = 5,

    /// <summary>A member.</summary>
    Member = 6,

    /// <summary>A department.</summary>
    Department = 7,

    /// <summary>A volunteer.</summary>
    Volunteer = 8,

    /// <summary>A sponsor.</summary>
    Sponsor = 9,

    /// <summary>A campaign.</summary>
    Campaign = 10,

    /// <summary>A discipline.</summary>
    Discipline = 11,

    /// <summary>A sport collaborator.</summary>
    SportCollaborator = 12,
}
