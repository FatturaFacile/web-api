// <copyright file="LedgerBudget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A budget of one fiscal year (Laravel "LedgerBudget", table "gl_budgets"): a named, versioned plan of amounts by account, cost center
/// and period (<see cref="LedgerBudgetLine"/>). A draft can be edited; once approved it is locked and a change goes through a new version.
/// </summary>
/// <param name="fiscalYearId">The fiscal year.</param>
/// <param name="name">The name.</param>
/// <param name="version">The version, from 1.</param>
public sealed class LedgerBudget(Guid fiscalYearId, string name, int version) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 190;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// The first version of a budget.
    /// </summary>
    public const int FirstVersion = 1;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the fiscal year the budget is for.
    /// </summary>
    public Guid FiscalYearId { get; } = fiscalYearId;

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the version.
    /// </summary>
    public int Version { get; } = version >= FirstVersion ? version : throw new ArgumentOutOfRangeException(nameof(version), "The version starts at 1.");

    /// <summary>
    /// Gets the status, see <see cref="BudgetStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = BudgetStatuses.Draft;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the user who approved the budget.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the instant the budget was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the budget is approved (and so locked).
    /// </summary>
    public bool IsApproved => string.Equals(Status, BudgetStatuses.Approved, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/> for none.</param>
    public void Annotate(string? notes) => Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));

    /// <summary>
    /// Approves the budget; approving an approved budget changes nothing.
    /// </summary>
    /// <param name="at">The instant.</param>
    /// <param name="by">The approver.</param>
    public void Approve(DateTime at, Guid by)
    {
        if (IsApproved)
        {
            return;
        }

        Status = BudgetStatuses.Approved;
        ApprovedAt = at;
        ApprovedBy = by;
    }
}
