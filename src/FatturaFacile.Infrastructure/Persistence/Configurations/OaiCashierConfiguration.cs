// <copyright file="OaiCashierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiCashier"/> to "oai_cashiers".</summary>
public sealed class OaiCashierConfiguration : IEntityTypeConfiguration<OaiCashier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiCashier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_cashiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.RemoteId).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.FiscalId).HasMaxLength(40);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Email).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(40);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.RemoteId });
    }
}
