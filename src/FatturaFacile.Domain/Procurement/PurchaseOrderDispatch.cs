// <copyright file="PurchaseOrderDispatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// One transmission of a purchase order to the supplier by PDF, e-mail, EDI or Peppol (table "purchase_order_dispatches").
/// </summary>
/// <param name="purchaseOrderId">The transmitted order.</param>
/// <param name="channel">The channel (see <see cref="PurchaseOrderDispatchChannels"/>).</param>
/// <param name="messageReference">The reference of the message.</param>
/// <param name="dispatchedAt">The moment of the transmission.</param>
public sealed class PurchaseOrderDispatch(Guid purchaseOrderId, string channel, string messageReference, DateTime dispatchedAt)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a transmission that left (the only one the module writes).
    /// </summary>
    public const string SentStatus = "sent";

    /// <summary>
    /// The maximum length of the recipient.
    /// </summary>
    public const int RecipientMaxLength = 190;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the transmitted order.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the channel.
    /// </summary>
    public string Channel { get; } = PurchaseOrderDispatchChannels.IsValid(channel)
        ? channel
        : throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unknown dispatch channel.");

    /// <summary>
    /// Gets the status of the transmission.
    /// </summary>
    public string Status { get; } = SentStatus;

    /// <summary>
    /// Gets the recipient (an e-mail address or a network identifier).
    /// </summary>
    public string? Recipient { get; private set; }

    /// <summary>
    /// Gets the reference of the message.
    /// </summary>
    public string MessageReference { get; } = CatalogText.Required(messageReference, 100, nameof(messageReference));

    /// <summary>
    /// Gets the moment of the transmission.
    /// </summary>
    public DateTime DispatchedAt { get; } = dispatchedAt;

    /// <summary>
    /// Gets the user who dispatched the order.
    /// </summary>
    public Guid? DispatchedBy { get; private set; }

    /// <summary>
    /// Gets the JSON object with the facts of the transmission (the status of the order at that time).
    /// </summary>
    public string? Metadata { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records who sent the order, to whom, and the facts of the transmission.
    /// </summary>
    /// <param name="recipient">The recipient, or <see langword="null"/>.</param>
    /// <param name="user">The dispatching user, or <see langword="null"/>.</param>
    /// <param name="metadata">The JSON object of the facts, or <see langword="null"/>.</param>
    public void Describe(string? recipient, Guid? user, string? metadata)
    {
        Recipient = CatalogText.Optional(recipient, RecipientMaxLength, nameof(recipient));
        DispatchedBy = user;
        Metadata = metadata;
    }
}
