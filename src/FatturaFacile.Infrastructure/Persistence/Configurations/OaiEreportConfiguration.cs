// <copyright file="OaiEreportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiEreport"/> to "oai_ereports".</summary>
public sealed class OaiEreportConfiguration : IEntityTypeConfiguration<OaiEreport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiEreport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_ereports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Kind).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.RemoteId).HasMaxLength(100);
        _ = builder.Property(e => e.FiscalId).HasMaxLength(40);
        _ = builder.Property(e => e.TypeCode).HasMaxLength(4);
        _ = builder.Property(e => e.DocumentId).HasMaxLength(80);
        _ = builder.Property(e => e.State).HasMaxLength(30);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(60);
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(2000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Kind, e.State });
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Kind, e.RemoteId }).IsUnique();
    }
}
