// <copyright file="ContractDocumentVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// One version of the text of a contract (table "contract_document_versions"): an edit or a document assembled from a template.
/// Review comments hang on a version.
/// </summary>
public sealed class ContractDocumentVersion : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The source of a version typed by hand.</summary>
    public const string EditSource = "edit";

    /// <summary>The source of a version assembled from a template.</summary>
    public const string TemplateSource = "template";

    /// <summary>The source of a version that is the text of the counterparty.</summary>
    public const string CounterpartySource = "counterparty";

    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractDocumentVersion"/> class.
    /// </summary>
    /// <param name="contractKind">The kind of contract, see <see cref="ContractKinds"/>.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="versionNo">The number of the version, starting at 1.</param>
    /// <param name="body">The text.</param>
    /// <param name="source">How the version was made.</param>
    /// <param name="bodyHash">The SHA-256 of the text, in hexadecimal.</param>
    public ContractDocumentVersion(string contractKind, Guid contractId, int versionNo, string body, string source, string bodyHash)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractKind = ContractKinds.All.Contains(contractKind, StringComparer.Ordinal)
            ? contractKind
            : throw new ArgumentOutOfRangeException(nameof(contractKind), contractKind, "The value is not accepted.");
        ContractId = contractId;
        VersionNo = versionNo;
        Body = body;
        Source = CatalogText.Required(source, 40, nameof(source));
        BodyHash = CatalogText.Required(bodyHash, 64, nameof(bodyHash));
    }

    /// <summary>Initializes a new instance of the <see cref="ContractDocumentVersion"/> class for the persistence layer.</summary>
    private ContractDocumentVersion()
    {
        ContractKind = string.Empty;
        Body = string.Empty;
        Source = EditSource;
        BodyHash = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of contract.</summary>
    public string ContractKind { get; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the number of the version.</summary>
    public int VersionNo { get; }

    /// <summary>Gets the text.</summary>
    public string Body { get; }

    /// <summary>Gets how the version was made.</summary>
    public string Source { get; }

    /// <summary>Gets the template the text was assembled from.</summary>
    public Guid? TemplateId { get; private set; }

    /// <summary>Gets the values the template was filled with, as a JSON object.</summary>
    public string? Variables { get; private set; }

    /// <summary>Gets the negotiation round the version belongs to.</summary>
    public Guid? RoundId { get; private set; }

    /// <summary>Gets the author.</summary>
    public Guid? AuthorId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the SHA-256 of the text.</summary>
    public string BodyHash { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records where the version comes from.</summary>
    /// <param name="roundId">The open negotiation round, or null.</param>
    /// <param name="authorId">The author, or null.</param>
    /// <param name="notes">The notes, or null.</param>
    /// <param name="templateId">The template, or null.</param>
    /// <param name="variables">The template values as a JSON object, or null.</param>
    public void RecordOrigin(Guid? roundId, Guid? authorId, string? notes, Guid? templateId, string? variables)
    {
        RoundId = roundId;
        AuthorId = authorId;
        Notes = notes;
        TemplateId = templateId;
        Variables = variables;
    }
}
