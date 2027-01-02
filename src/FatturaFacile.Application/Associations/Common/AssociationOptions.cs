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

    /// <summary>
    /// Gets or sets the secret that signs the payment callbacks; without it every callback is refused.
    /// </summary>
    public string? PaymentWebhookSecret { get; set; }

    /// <summary>
    /// Gets or sets the largest enrolment upload, in kilobytes.
    /// </summary>
    public int UploadMaxKilobytes { get; set; } = 10240;

    /// <summary>
    /// Gets or sets the most rows one registry import may carry.
    /// </summary>
    public int ImportMaxRows { get; set; } = 5000;

    /// <summary>
    /// Gets or sets the lifetime of the member-area links, in days.
    /// </summary>
    public int AreaTokenDays { get; set; } = 30;

    /// <summary>
    /// Gets or sets the address of the member area the links point to.
    /// </summary>
    public string AreaUrl { get; set; } = "https://localhost:4200/association-area";
}
