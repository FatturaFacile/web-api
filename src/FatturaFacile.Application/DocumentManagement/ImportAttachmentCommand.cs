// <copyright file="ImportAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Files the attachment of another record as a new document.</summary>
/// <param name="AttachmentId">The attachment: an RFQ attachment or a portfolio effect scan.</param>
/// <param name="FolderId">The folder.</param>
public sealed record ImportAttachmentCommand(Guid? AttachmentId, Guid? FolderId) : ICommand<DmsDocumentDto>, ITransactionalRequest;
