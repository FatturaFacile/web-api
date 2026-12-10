// <copyright file="ContractClauseFallback.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// A weaker wording a negotiator may fall back to when the counterparty rejects the clause (table
/// "contract_clause_fallbacks"); rank 1 is the first fallback.
/// </summary>
public sealed class ContractClauseFallback : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest title.</summary>
    public const int TitleMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractClauseFallback"/> class.
    /// </summary>
    /// <param name="clauseId">The clause.</param>
    /// <param name="rank">The rank, 1 or more.</param>
    /// <param name="title">The title.</param>
    /// <param name="body">The text.</param>
    /// <param name="requiresApproval">Whether using the fallback needs an approval.</param>
    public ContractClauseFallback(Guid clauseId, int rank, string title, string body, bool requiresApproval)
    {
        ClauseId = clauseId;
        Rank = rank >= 1 ? rank : throw new ArgumentOutOfRangeException(nameof(rank), rank, "The rank starts at 1.");
        Title = CatalogText.Required(title, TitleMaxLength, nameof(title));
        Body = CatalogText.Required(body, int.MaxValue, nameof(body));
        RequiresApproval = requiresApproval;
    }

    /// <summary>Initializes a new instance of the <see cref="ContractClauseFallback"/> class for the persistence layer.</summary>
    private ContractClauseFallback()
    {
        Title = string.Empty;
        Body = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the clause.</summary>
    public Guid ClauseId { get; }

    /// <summary>Gets the rank; 1 is tried first.</summary>
    public int Rank { get; }

    /// <summary>Gets the title.</summary>
    public string Title { get; }

    /// <summary>Gets the text.</summary>
    public string Body { get; }

    /// <summary>Gets a value indicating whether using the fallback needs an approval.</summary>
    public bool RequiresApproval { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
