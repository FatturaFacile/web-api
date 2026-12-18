// <copyright file="RpSkillConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ResourceCapacity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RpSkill"/> to the rp_skills table.</summary>
public sealed class RpSkillConfiguration : IEntityTypeConfiguration<RpSkill>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RpSkill> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rp_skills");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Category).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.SkillName).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.RequiresCertification);
        _ = builder.Property(e => e.CertificationCode).HasMaxLength(60);
        _ = builder.HasIndex(e => new { e.TenantId, e.Category, e.SkillName }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
