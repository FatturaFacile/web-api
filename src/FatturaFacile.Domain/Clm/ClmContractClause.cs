// <copyright file="ClmContractClause.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// A clause of a contract (table "clm_contract_agreement_clauses"), cloned from a template or written for the contract.
/// </summary>
public sealed class ClmContractClause : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ClmContractClause"/> class.
    /// </summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="values">The content of the clause.</param>
    public ClmContractClause(Guid contractId, ClmClauseValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        ContractId = contractId;
        TemplateId = values.TemplateId;
        ClauseCode = CatalogText.Required(values.Code, ClmClauseTemplate.CodeMaxLength, nameof(values));
        Category = ClmClauseCategories.All.Contains(values.Category, StringComparer.Ordinal)
            ? values.Category
            : throw new ArgumentOutOfRangeException(nameof(values), values.Category, "The category is not accepted.");
        Title = CatalogText.Required(values.Title, ClmClauseTemplate.TitleMaxLength, nameof(values));
        Body = CatalogText.Required(values.Body, int.MaxValue, nameof(values));
        IsOnerousArt1341 = values.IsOnerousArt1341;
        IsCustomOverride = values.IsCustomOverride;
        ClauseVersion = values.ClauseVersion;
        SortOrder = values.SortOrder;
    }

    /// <summary>Initializes a new instance of the <see cref="ClmContractClause"/> class for the persistence layer.</summary>
    private ClmContractClause()
    {
        ClauseCode = string.Empty;
        Category = string.Empty;
        Title = string.Empty;
        Body = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the template the clause was cloned from.</summary>
    public Guid? TemplateId { get; }

    /// <summary>Gets the code.</summary>
    public string ClauseCode { get; }

    /// <summary>Gets the category.</summary>
    public string Category { get; }

    /// <summary>Gets the title.</summary>
    public string Title { get; }

    /// <summary>Gets the clause text.</summary>
    public string Body { get; }

    /// <summary>Gets a value indicating whether the clause is onerous under Articles 1341 and 1342 of the Italian Civil Code.</summary>
    public bool IsOnerousArt1341 { get; }

    /// <summary>Gets a value indicating whether the clause was written for this contract.</summary>
    public bool IsCustomOverride { get; }

    /// <summary>Gets the revision of the template the clause was cloned from.</summary>
    public int ClauseVersion { get; }

    /// <summary>Gets the position in the contract.</summary>
    public int SortOrder { get; }

    /// <summary>Gets when the onerous clause was specifically approved.</summary>
    public DateTime? Art1341AcknowledgedAt { get; private set; }

    /// <summary>Gets who specifically approved the onerous clause.</summary>
    public string? Art1341AcknowledgedBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the specific written approval of an onerous clause.</summary>
    /// <param name="acknowledgedAt">The UTC instant.</param>
    /// <param name="acknowledgedBy">The name of the signer.</param>
    public void Acknowledge(DateTime acknowledgedAt, string acknowledgedBy)
    {
        Art1341AcknowledgedAt = acknowledgedAt;
        Art1341AcknowledgedBy = CatalogText.Required(acknowledgedBy, ClmContractAgreement.TitleMaxLength, nameof(acknowledgedBy));
    }
}
