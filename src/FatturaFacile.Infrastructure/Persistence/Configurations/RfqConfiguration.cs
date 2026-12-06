// <copyright file="RfqConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Rfq"/> to "procurement_rfqs".
/// </summary>
public sealed class RfqConfiguration : IEntityTypeConfiguration<Rfq>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Rfq> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_rfqs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RfqNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(r => r.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.Description);
        _ = builder.Property(r => r.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(r => r.Incoterms).HasMaxLength(16);
        _ = builder.Property(r => r.EvaluationWeightsJson).HasColumnName("evaluation_weights");
        _ = builder.Property(r => r.AwardMode).HasMaxLength(20);
        _ = builder.Property(r => r.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.RfqNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(r => r.Status);
    }
}
