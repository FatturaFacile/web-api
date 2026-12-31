// <copyright file="DownloadAttachmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Downloads an attachment of a message.</summary>
/// <param name="Id">The message.</param>
/// <param name="AttachmentId">The attachment.</param>
public sealed record DownloadAttachmentQuery(Guid Id, Guid AttachmentId) : IRequest<CertifiedMailFile>;
