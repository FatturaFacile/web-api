// <copyright file="PagoPaIntermediaryConfigConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PagoPaIntermediaryConfig"/> to the pagopa_intermediary_configs table.</summary>
public sealed class PagoPaIntermediaryConfigConfiguration : IEntityTypeConfiguration<PagoPaIntermediaryConfig>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaIntermediaryConfig> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_intermediary_configs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.CreditorFiscalCode).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.CreditorName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.StationId).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IntermediaryId).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ApplicationCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.AuxDigit).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.SegregationCode).HasMaxLength(2);
        _ = builder.Property(e => e.CbillCode).HasMaxLength(8);
        _ = builder.Property(e => e.Transport).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Provider).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GpdBaseUrl).HasMaxLength(255);
        _ = builder.Property(e => e.AcaBaseUrl).HasMaxLength(255);
        _ = builder.Property(e => e.FdrBaseUrl).HasMaxLength(255);
        _ = builder.Property(e => e.ApiKey);
        _ = builder.Property(e => e.MtlsCertificatePem);
        _ = builder.Property(e => e.MtlsPrivateKeyPem);
        _ = builder.Property(e => e.AppIoServiceId).HasMaxLength(80);
        _ = builder.Property(e => e.AppIoApiKey);
        _ = builder.Property(e => e.DefaultIban).HasMaxLength(40);
        _ = builder.Property(e => e.SecondaryIban).HasMaxLength(40);
        _ = builder.Property(e => e.SplitRules);
        _ = builder.Property(e => e.WebhookSlug).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.WebhookSecret);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.WebhookSlug).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CreditorFiscalCode, e.StationId });
    }
}
