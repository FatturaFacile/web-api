// <copyright file="ArubaConfigurationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ArubaConfiguration"/> to the aruba_configurations table.</summary>
public sealed class ArubaConfigurationConfiguration : IEntityTypeConfiguration<ArubaConfiguration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ArubaConfiguration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aruba_configurations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Environment).HasMaxLength(20);
        _ = builder.Property(e => e.Username);
        _ = builder.Property(e => e.Password);
        _ = builder.Property(e => e.AccessToken);
        _ = builder.Property(e => e.RefreshToken);
        _ = builder.Property(e => e.AccessTokenExpiresAt);
        _ = builder.Property(e => e.RefreshTokenExpiresAt);
        _ = builder.Property(e => e.CodiceDestinatario).HasMaxLength(10);
        _ = builder.Property(e => e.WebhookSecret);
        _ = builder.Property(e => e.WebhookSecretHash).HasMaxLength(64);
        _ = builder.Property(e => e.SenderVatCode).HasMaxLength(30);
        _ = builder.Property(e => e.SenderCountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.AutoSign);
        _ = builder.Property(e => e.Enabled);
        _ = builder.Property(e => e.Tier);
        _ = builder.Property(e => e.HourlyLimit);
        _ = builder.Property(e => e.HourlyUsed);
        _ = builder.Property(e => e.HourlyWindowStartedAt);
        _ = builder.Property(e => e.AnnualLimit);
        _ = builder.Property(e => e.UsedSpaceKb);
        _ = builder.Property(e => e.MaxSpaceKb);
        _ = builder.Property(e => e.UserInfo).HasConversion(ArubaJsonConversions.StringMapConverter, ArubaJsonConversions.StringMapComparer);
        _ = builder.Property(e => e.LastSigninAt);
        _ = builder.Property(e => e.LastConnectionTestAt);
        _ = builder.Property(e => e.LastSyncOutAt);
        _ = builder.Property(e => e.LastSyncInAt);
        _ = builder.Property(e => e.LastMulticedentiSyncAt);
        _ = builder.Property(e => e.LastUsageUpdateAt);
        _ = builder.Property(e => e.LastError);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasIndex(e => e.WebhookSecretHash);
    }
}
