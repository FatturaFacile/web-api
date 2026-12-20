// <copyright file="PortalAttachmentStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Portal;

/// <summary>
/// File-system storage options for customer portal attachments.
/// </summary>
public sealed class PortalAttachmentStorageOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "PortalAttachmentStorage";

    /// <summary>Gets or sets the root storage directory.</summary>
    public string? Directory { get; set; }
}
