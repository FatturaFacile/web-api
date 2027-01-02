// <copyright file="CrmAutomationStepLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmAutomationStepLog"/> to "crm_automation_step_logs".</summary>
public sealed class CrmAutomationStepLogConfiguration : IEntityTypeConfiguration<CrmAutomationStepLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmAutomationStepLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_automation_step_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StepType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Message).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.EnrollmentId });
        _ = builder.HasOne<CrmAutomationEnrollment>().WithMany().HasForeignKey(e => e.EnrollmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
