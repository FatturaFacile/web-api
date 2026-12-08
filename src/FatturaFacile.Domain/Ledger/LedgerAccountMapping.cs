// <copyright file="LedgerAccountMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A cross-standard account mapping (table "gl_account_mappings", Laravel "AccountMapping"): links an account of one chart or
/// standard to an account or classification line of another one.
/// </summary>
public sealed class LedgerAccountMapping : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the standards and of the target code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the target name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The allocation of a mapping that gets the whole balance.
    /// </summary>
    public const decimal FullAllocation = 100m;

    /// <summary>
    /// The tolerance of the allocation check (Laravel "100.0001").
    /// </summary>
    public const decimal AllocationTolerance = 0.0001m;

    /// <summary>
    /// Initializes a new instance of the <see cref="LedgerAccountMapping"/> class.
    /// </summary>
    /// <param name="values">The attributes.</param>
    public LedgerAccountMapping(LedgerAccountMappingValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        Apply(values);
    }

    private LedgerAccountMapping()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the account of the source standard.
    /// </summary>
    public Guid SourceAccountId { get; private set; }

    /// <summary>
    /// Gets the account of the target standard, when it exists in the chart.
    /// </summary>
    public Guid? TargetAccountId { get; private set; }

    /// <summary>
    /// Gets the source standard.
    /// </summary>
    public string SourceStandard { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the target standard.
    /// </summary>
    public string TargetStandard { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the code of the target account.
    /// </summary>
    public string TargetAccountCode { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the name of the target account.
    /// </summary>
    public string TargetAccountName { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the kind of mapping.
    /// </summary>
    public string MappingType { get; private set; } = MappingTypes.Direct;

    /// <summary>
    /// Gets a value indicating whether the mapping can be navigated from the target back to the source.
    /// </summary>
    public bool IsBidirectional { get; private set; }

    /// <summary>
    /// Gets the share of the source balance that goes to the target (0.01 to 100).
    /// </summary>
    public decimal AllocationPercentage { get; private set; }

    /// <summary>
    /// Gets the free notes, when any.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the mapping is in force.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Replaces every attribute of the mapping.
    /// </summary>
    /// <param name="values">The attributes.</param>
    /// <exception cref="ArgumentException">The mapping type is not accepted or a text is blank.</exception>
    public void Apply(LedgerAccountMappingValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (!MappingTypes.IsValid(values.MappingType))
        {
            throw new ArgumentException("The mapping type is not accepted.", nameof(values));
        }

        SourceAccountId = values.SourceAccountId;
        TargetAccountId = values.TargetAccountId;
        SourceStandard = CatalogText.Required(values.SourceStandard, CodeMaxLength, nameof(values));
        TargetStandard = CatalogText.Required(values.TargetStandard, CodeMaxLength, nameof(values));
        TargetAccountCode = CatalogText.Required(values.TargetAccountCode, CodeMaxLength, nameof(values));
        TargetAccountName = CatalogText.Required(values.TargetAccountName, NameMaxLength, nameof(values));
        MappingType = values.MappingType;
        IsBidirectional = values.IsBidirectional;
        AllocationPercentage = Math.Round(values.AllocationPercentage, 4, MidpointRounding.AwayFromZero);
        Notes = CatalogText.Optional(values.Notes, NotesMaxLength, nameof(values));
        IsActive = values.IsActive;
    }
}
