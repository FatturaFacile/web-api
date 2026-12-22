// <copyright file="DownloadPortalAttachmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Attachments;

/// <summary>
/// Downloads an attachment via a customer portal magic-link token after verifying ownership and scope.
/// </summary>
/// <param name="Token">The plaintext magic-link token.</param>
/// <param name="AttachmentId">The attachment identifier.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record DownloadPortalAttachmentQuery(
    string Token,
    Guid AttachmentId,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalAttachmentFileDto>;
