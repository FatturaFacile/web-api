// <copyright file="CrmAutomationEnrollmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmAutomationEnrollment"/> to "crm_automation_enrollments".</summary>
public sealed class CrmAutomationEnrollmentConfiguration : IEntityTypeConfiguration<CrmAutomationEnrollment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmAutomationEnrollment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_automation_enrollments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ExitReason).HasMaxLength(40);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.NextRunAt });
        _ = builder.HasIndex(e => e.ContactId);
        _ = builder.HasIndex(e => e.LeadId);
        _ = builder.HasOne<CrmAutomationSequence>().WithMany().HasForeignKey(e => e.SequenceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
