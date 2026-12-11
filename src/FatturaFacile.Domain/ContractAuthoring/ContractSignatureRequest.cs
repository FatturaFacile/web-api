// <copyright file="ContractSignatureRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// An e-signature request for one document version (table "contract_signature_requests"): the order of the signers, the
/// provider and the hash of the text that is signed. The signers and the audit trail hang on the request.
/// </summary>
public sealed class ContractSignatureRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The name of the provider that is built in.</summary>
    public const string InternalProvider = "internal";

    /// <summary>The longest provider name.</summary>
    public const int ProviderMaxLength = 40;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractSignatureRequest"/> class in the draft state.
    /// </summary>
    /// <param name="contractKind">The kind of contract, see <see cref="ContractKinds"/>.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="documentVersionId">The text that is signed.</param>
    /// <param name="provider">The provider.</param>
    /// <param name="orderMode">The order of the signers, see <see cref="ContractSignatureOrderModes"/>.</param>
    /// <param name="documentHash">The SHA-256 of the text.</param>
    /// <param name="expiresOn">The day the request expires, or null.</param>
    public ContractSignatureRequest(string contractKind, Guid contractId, Guid documentVersionId, string provider, string orderMode, string documentHash, DateOnly? expiresOn)
    {
        ContractKind = ContractKinds.All.Contains(contractKind, StringComparer.Ordinal)
            ? contractKind
            : throw new ArgumentOutOfRangeException(nameof(contractKind), contractKind, "The value is not accepted.");
        ContractId = contractId;
        DocumentVersionId = documentVersionId;
        Provider = CatalogText.Required(provider, ProviderMaxLength, nameof(provider));
        OrderMode = ContractSignatureOrderModes.All.Contains(orderMode, StringComparer.Ordinal)
            ? orderMode
            : throw new ArgumentOutOfRangeException(nameof(orderMode), orderMode, "The value is not accepted.");
        DocumentHash = CatalogText.Required(documentHash, 64, nameof(documentHash));
        ExpiresOn = expiresOn;
        Status = ContractSignatureStatuses.Draft;
    }

    private ContractSignatureRequest()
    {
        ContractKind = string.Empty;
        Provider = string.Empty;
        OrderMode = ContractSignatureOrderModes.Sequential;
        DocumentHash = string.Empty;
        Status = ContractSignatureStatuses.Draft;
    }

    /// <summary>Gets the company the request belongs to.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of contract.</summary>
    public string ContractKind { get; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the text that is signed.</summary>
    public Guid DocumentVersionId { get; }

    /// <summary>Gets the provider.</summary>
    public string Provider { get; }

    /// <summary>Gets the reference the provider gave the request, or null before it is sent.</summary>
    public string? ProviderReference { get; private set; }

    /// <summary>Gets the state, see <see cref="ContractSignatureStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the order of the signers.</summary>
    public string OrderMode { get; }

    /// <summary>Gets the SHA-256 of the text that is signed.</summary>
    public string DocumentHash { get; }

    /// <summary>Gets the day the request expires, or null.</summary>
    public DateOnly? ExpiresOn { get; }

    /// <summary>Gets when the request was sent, or null.</summary>
    public DateTime? SentAt { get; private set; }

    /// <summary>Gets when every signer had signed, or null.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets a value indicating whether the request can still be signed, sent or cancelled.</summary>
    public bool IsOpen => ContractSignatureStatuses.Open.Contains(Status, StringComparer.Ordinal);

    /// <summary>Sets the company of the request.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Marks the draft as sent to its provider.</summary>
    /// <param name="providerReference">The reference the provider gave the request.</param>
    /// <param name="at">When the request was sent.</param>
    /// <exception cref="InvalidOperationException">The request is not a draft.</exception>
    public void MarkSent(string providerReference, DateTime at)
    {
        if (!string.Equals(Status, ContractSignatureStatuses.Draft, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a draft request can be sent.");
        }

        ProviderReference = CatalogText.Required(providerReference, 120, nameof(providerReference));
        SentAt = at;
        Status = ContractSignatureStatuses.Sent;
    }

    /// <summary>Marks a sent request as signed by every signer.</summary>
    /// <param name="at">When the last signer signed.</param>
    /// <exception cref="InvalidOperationException">The request is not sent.</exception>
    public void Complete(DateTime at)
    {
        EnsureSent();
        CompletedAt = at;
        Status = ContractSignatureStatuses.Completed;
    }

    /// <summary>Marks a sent request as declined by a signer.</summary>
    /// <exception cref="InvalidOperationException">The request is not sent.</exception>
    public void Decline()
    {
        EnsureSent();
        Status = ContractSignatureStatuses.Declined;
    }

    /// <summary>Marks a sent request as expired.</summary>
    /// <exception cref="InvalidOperationException">The request is not sent.</exception>
    public void Expire()
    {
        EnsureSent();
        Status = ContractSignatureStatuses.Expired;
    }

    /// <summary>Marks a draft or sent request as cancelled.</summary>
    /// <exception cref="InvalidOperationException">The request is closed already.</exception>
    public void Cancel()
    {
        if (!IsOpen)
        {
            throw new InvalidOperationException("Only a draft or sent request can be cancelled.");
        }

        Status = ContractSignatureStatuses.Cancelled;
    }

    private void EnsureSent()
    {
        if (!string.Equals(Status, ContractSignatureStatuses.Sent, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The request is not sent.");
        }
    }
}
