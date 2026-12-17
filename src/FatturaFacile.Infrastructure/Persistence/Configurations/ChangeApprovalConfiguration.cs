// <copyright file="ChangeApprovalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ChangeApproval"/> to plm_change_approvals.</summary>
public sealed class ChangeApprovalConfiguration : IEntityTypeConfiguration<ChangeApproval>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChangeApproval> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_change_approvals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ChangeOrderId);
        _ = builder.Property(e => e.ApproverId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Department).HasMaxLength(20);
        _ = builder.Property(e => e.ActorRole).HasMaxLength(64);
        _ = builder.Property(e => e.SignOffHash).HasMaxLength(64);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.Comment).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChangeOrderId, e.Sequence });
        _ = builder.HasIndex(e => new { e.TenantId, e.ChangeOrderId, e.Department }).IsUnique().HasFilter("deleted_at IS NULL AND department IS NOT NULL");
    }
}
