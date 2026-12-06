// <copyright file="UpdateRfqAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Shows or hides an RFQ attachment to the invited suppliers (Laravel "UpdateRfqAttachmentRequest").
/// </summary>
/// <param name="RfqId">The RFQ.</param>
/// <param name="AttachmentId">The attachment.</param>
/// <param name="IsVisibleToSuppliers">Whether the suppliers see the attachment, if sent.</param>
public sealed record UpdateRfqAttachmentCommand(Guid RfqId, Guid AttachmentId, bool? IsVisibleToSuppliers) : ICommand<RfqAttachmentDto>, ITransactionalRequest;
