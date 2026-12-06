// <copyright file="JournalLineLettering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The lettering of a posted ledger line (Laravel "JournalLineLettering", table "journal_line_letterings"): lines of one account and
/// partner whose debits and credits cancel out share a code. The posted line is immutable, so the lettering lives here.
/// </summary>
/// <param name="journalLineId">The lettered line.</param>
/// <param name="accountId">The account of the line.</param>
/// <param name="letteringCode">The code shared by the lettered lines (AA, AB, ...).</param>
/// <param name="letteredOn">The date of the lettering.</param>
public sealed class JournalLineLettering(Guid journalLineId, Guid accountId, string letteringCode, DateOnly letteredOn) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a lettering code.
    /// </summary>
    public const int CodeMaxLength = 20;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the lettered line.
    /// </summary>
    public Guid JournalLineId { get; } = journalLineId;

    /// <summary>
    /// Gets the account of the line.
    /// </summary>
    public Guid AccountId { get; } = accountId;

    /// <summary>
    /// Gets the code shared by the lettered lines.
    /// </summary>
    public string LetteringCode { get; } = letteringCode;

    /// <summary>
    /// Gets the date of the lettering.
    /// </summary>
    public DateOnly LetteredOn { get; } = letteredOn;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
