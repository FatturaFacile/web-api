// <copyright file="DeleteRfqAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Deletes an RFQ attachment and its stored file.
/// </summary>
/// <param name="RfqId">The RFQ.</param>
/// <param name="AttachmentId">The attachment.</param>
public sealed record DeleteRfqAttachmentCommand(Guid RfqId, Guid AttachmentId) : ICommand<bool>, ITransactionalRequest;
