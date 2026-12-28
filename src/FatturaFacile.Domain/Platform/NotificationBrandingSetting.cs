// <copyright file="NotificationBrandingSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>The look of the notification e-mails of a company (table "notification_branding_settings").</summary>
public sealed class NotificationBrandingSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default accent colour.</summary>
    public const string DefaultPrimaryColor = "#1890ff";

    /// <summary>The default header colour.</summary>
    public const string DefaultSecondaryColor = "#001529";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the address of the logo.</summary>
    public string? LogoUrl { get; set; }

    /// <summary>Gets or sets the accent colour.</summary>
    public string PrimaryColor { get; set; } = DefaultPrimaryColor;

    /// <summary>Gets or sets the header colour.</summary>
    public string SecondaryColor { get; set; } = DefaultSecondaryColor;

    /// <summary>Gets or sets the footer text.</summary>
    public string? FooterText { get; set; }

    /// <summary>Gets or sets the sender name.</summary>
    public string? SenderName { get; set; }

    /// <summary>Gets or sets the sender address.</summary>
    public string? SenderEmail { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
