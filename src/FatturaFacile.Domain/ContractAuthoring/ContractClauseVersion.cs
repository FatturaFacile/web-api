// <copyright file="ContractClauseVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// One immutable version of the text of a clause (table "contract_clause_versions").
/// </summary>
public sealed class ContractClauseVersion : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest change note.</summary>
    public const int ChangeNoteMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractClauseVersion"/> class.
    /// </summary>
    /// <param name="clauseId">The clause.</param>
    /// <param name="versionNo">The number of the version, starting at 1.</param>
    /// <param name="body">The text.</param>
    /// <param name="changeNote">What changed, or null.</param>
    public ContractClauseVersion(Guid clauseId, int versionNo, string body, string? changeNote)
    {
        ClauseId = clauseId;
        VersionNo = versionNo;
        Body = CatalogText.Required(body, int.MaxValue, nameof(body));
        ChangeNote = CatalogText.Optional(changeNote, ChangeNoteMaxLength, nameof(changeNote));
    }

    /// <summary>Initializes a new instance of the <see cref="ContractClauseVersion"/> class for the persistence layer.</summary>
    private ContractClauseVersion()
    {
        Body = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the clause.</summary>
    public Guid ClauseId { get; }

    /// <summary>Gets the number of the version.</summary>
    public int VersionNo { get; }

    /// <summary>Gets the text.</summary>
    public string Body { get; }

    /// <summary>Gets what changed.</summary>
    public string? ChangeNote { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
