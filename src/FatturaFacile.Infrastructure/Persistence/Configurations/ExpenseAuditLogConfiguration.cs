// <copyright file="ExpenseAuditLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseAuditLog"/> to the exm_audit_logs table.</summary>
public sealed class ExpenseAuditLogConfiguration : IEntityTypeConfiguration<ExpenseAuditLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseAuditLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_audit_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ExpenseReportId);
        _ = builder.Property(e => e.ExpenseLineId);
        _ = builder.Property(e => e.Action).HasMaxLength(60);
        _ = builder.Property(e => e.FromStatus).HasMaxLength(20);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(20);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.PayloadJson);
        _ = builder.HasIndex(e => e.ExpenseReportId);
    }
}
