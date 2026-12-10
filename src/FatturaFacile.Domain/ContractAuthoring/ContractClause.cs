// <copyright file="ContractClause.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// A reusable clause of the authoring library (table "contract_clauses"). The text lives in immutable versions
/// (<see cref="ContractClauseVersion"/>); the current version is the latest one.
/// </summary>
public sealed class ContractClause : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest code.</summary>
    public const int CodeMaxLength = 60;

    /// <summary>Longest title.</summary>
    public const int TitleMaxLength = 255;

    /// <summary>Longest category.</summary>
    public const int CategoryMaxLength = 60;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractClause"/> class.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="title">The title.</param>
    /// <param name="category">The category, or null.</param>
    public ContractClause(string code, string title, string? category)
    {
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Title = CatalogText.Required(title, TitleMaxLength, nameof(title));
        Category = CatalogText.Optional(category, CategoryMaxLength, nameof(category));
        Status = ContractClauseStatuses.Draft;
    }

    /// <summary>Initializes a new instance of the <see cref="ContractClause"/> class for the persistence layer.</summary>
    private ContractClause()
    {
        Code = string.Empty;
        Title = string.Empty;
        Status = ContractClauseStatuses.Draft;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the title.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the category.</summary>
    public string? Category { get; private set; }

    /// <summary>Gets the state, see <see cref="ContractClauseStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the number of the latest version (0 while the clause has none).</summary>
    public int CurrentVersionNo { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Changes the descriptive fields that are given.</summary>
    /// <param name="newCode">The code, or null to keep it.</param>
    /// <param name="newTitle">The title, or null to keep it.</param>
    /// <param name="changeCategory">Whether the category is part of the change.</param>
    /// <param name="newCategory">The category, or null to clear it (when <paramref name="changeCategory"/> is true).</param>
    public void Describe(string? newCode, string? newTitle, bool changeCategory, string? newCategory)
    {
        Code = newCode is null ? Code : CatalogText.Required(newCode, CodeMaxLength, nameof(newCode));
        Title = newTitle is null ? Title : CatalogText.Required(newTitle, TitleMaxLength, nameof(newTitle));
        Category = changeCategory ? CatalogText.Optional(newCategory, CategoryMaxLength, nameof(newCategory)) : Category;
    }

    /// <summary>Points the clause at a new latest version.</summary>
    /// <param name="versionNo">The number of the new version, higher than the current one.</param>
    /// <exception cref="ArgumentOutOfRangeException">The version does not follow the current one.</exception>
    public void AdvanceTo(int versionNo)
    {
        CurrentVersionNo = versionNo > CurrentVersionNo
            ? versionNo
            : throw new ArgumentOutOfRangeException(nameof(versionNo), versionNo, "The new version must follow the current one.");
    }

    /// <summary>Moves the clause to a state; the rules about versions and retirement are the caller's.</summary>
    /// <param name="newStatus">The state.</param>
    /// <exception cref="ArgumentOutOfRangeException">The state is not one of <see cref="ContractClauseStatuses"/>.</exception>
    public void MoveTo(string newStatus)
    {
        Status = ContractClauseStatuses.All.Contains(newStatus, StringComparer.Ordinal)
            ? newStatus
            : throw new ArgumentOutOfRangeException(nameof(newStatus), newStatus, "The value is not accepted.");
    }
}
