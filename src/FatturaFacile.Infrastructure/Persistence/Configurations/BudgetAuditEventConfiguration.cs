// <copyright file="BudgetAuditEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetAuditEvent"/>.</summary>
public sealed class BudgetAuditEventConfiguration : IEntityTypeConfiguration<BudgetAuditEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetAuditEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_audit_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SubjectType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SubjectId);
        _ = builder.Property(e => e.Action).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(20);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(20);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Comment).HasMaxLength(1000);
        _ = builder.Property(e => e.PayloadJson).HasColumnName("payload");
        _ = builder.HasIndex(e => new { e.TenantId, e.SubjectType, e.SubjectId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
