// <copyright file="AssociationOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Configuration options for the Associations module.
/// </summary>
public sealed class AssociationOptions
{
    /// <summary>
    /// Gets or sets the HMAC secret used to sign association QR credentials.
    /// </summary>
    public string CredentialSecret { get; set; } = "associations.credential|default-dev-key";

    /// <summary>
    /// Gets or sets the validity duration in hours for online instalment payment links.
    /// </summary>
    public int PaymentLinkHours { get; set; } = 24;
}
