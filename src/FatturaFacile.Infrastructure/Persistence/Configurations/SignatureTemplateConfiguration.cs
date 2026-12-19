// <copyright file="SignatureTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SignatureTemplate"/> to the signature_templates table.</summary>
public sealed class SignatureTemplateConfiguration : IEntityTypeConfiguration<SignatureTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SignatureTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("signature_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Name).HasMaxLength(160);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(40);
        _ = builder.Property(e => e.RequiredLevel).HasMaxLength(8);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(8);
        _ = builder.Property(e => e.ProviderConfigId);
        _ = builder.Property(e => e.RoutingMode).HasMaxLength(12);
        _ = builder.Property(e => e.ExpirationDays);
        _ = builder.Property(e => e.ReminderDaysJson);
        _ = builder.Property(e => e.MinAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.AmountCurrency).HasMaxLength(3);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.DocumentType });
    }
}
