// <copyright file="PrjStatusHistoryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjStatusHistory"/>.</summary>
public sealed class PrjStatusHistoryConfiguration : IEntityTypeConfiguration<PrjStatusHistory>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjStatusHistory> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_status_history");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.FromStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ToStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ChangeReason).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
