// <copyright file="OaiCompanyConfigurationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiCompanyConfiguration"/> to "oai_company_configurations".</summary>
public sealed class OaiCompanyConfigurationConfiguration : IEntityTypeConfiguration<OaiCompanyConfiguration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiCompanyConfiguration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_company_configurations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.FiscalId).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.RemoteId).HasMaxLength(100);
        _ = builder.Property(e => e.VatId).HasMaxLength(40);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Email).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ReceiptsTaxCode).HasMaxLength(16);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Country, e.FiscalId });
    }
}
