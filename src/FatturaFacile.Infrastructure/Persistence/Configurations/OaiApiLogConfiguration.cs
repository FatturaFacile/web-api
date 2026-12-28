// <copyright file="OaiApiLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiApiLog"/> to "oai_api_logs".</summary>
public sealed class OaiApiLogConfiguration : IEntityTypeConfiguration<OaiApiLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiApiLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_api_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Method).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Path).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Environment).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(400);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.CreatedAt });
    }
}
