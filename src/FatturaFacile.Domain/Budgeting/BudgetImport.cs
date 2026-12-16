// <copyright file="BudgetImport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>A file import of budget lines into a draft version and its outcome.</summary>
public sealed class BudgetImport : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the version.</summary>
    public Guid VersionId { get; set; }

    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the format, "xlsx" or "csv".</summary>
    public string Format { get; set; } = string.Empty;

    /// <summary>Gets or sets the mode.</summary>
    public string Mode { get; set; } = BudgetImportModes.Merge;

    /// <summary>Gets or sets the outcome.</summary>
    public string Status { get; set; } = BudgetImportStatuses.Imported;

    /// <summary>Gets or sets the rows read.</summary>
    public int TotalRows { get; set; }

    /// <summary>Gets or sets the rows written.</summary>
    public int ImportedRows { get; set; }

    /// <summary>Gets or sets the rows with problems.</summary>
    public int ErrorRows { get; set; }

    /// <summary>Gets or sets the problems, as JSON.</summary>
    public string? ErrorsJson { get; set; }

    /// <summary>Gets or sets the user who imported.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
