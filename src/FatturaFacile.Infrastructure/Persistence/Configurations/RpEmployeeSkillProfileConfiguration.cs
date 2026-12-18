// <copyright file="RpEmployeeSkillProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ResourceCapacity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RpEmployeeSkillProfile"/> to the rp_employee_skill_profiles table.</summary>
public sealed class RpEmployeeSkillProfileConfiguration : IEntityTypeConfiguration<RpEmployeeSkillProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RpEmployeeSkillProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rp_employee_skill_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.SkillId);
        _ = builder.Property(e => e.ProficiencyLevel);
        _ = builder.Property(e => e.ValidUntilDate);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.SkillId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => e.SkillId);
    }
}
