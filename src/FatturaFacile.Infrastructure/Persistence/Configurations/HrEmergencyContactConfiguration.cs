// <copyright file="HrEmergencyContactConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EmergencyContact"/> to the hr_employee_emergency_contacts table.</summary>
public sealed class HrEmergencyContactConfiguration : IEntityTypeConfiguration<EmergencyContact>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EmergencyContact> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_employee_emergency_contacts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Relationship).HasMaxLength(80);
        _ = builder.Property(e => e.Phone).IsRequired();
        _ = builder.Property(e => e.AlternatePhone);
        _ = builder.Property(e => e.Email).HasMaxLength(191);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
