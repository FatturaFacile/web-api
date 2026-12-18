// <copyright file="AttEmployeeProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttEmployeeProfile"/>.</summary>
public sealed class AttEmployeeProfileConfiguration : IEntityTypeConfiguration<AttEmployeeProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttEmployeeProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.IsCrossBorderCommuter);
        _ = builder.Property(e => e.TeleworkMaxPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.MealVoucherEligible);
        _ = builder.Property(e => e.MealVoucherMinWorkedMinutes);
        _ = builder.Property(e => e.GeofencingRequiredOnsite);
        _ = builder.Property(e => e.AllowRemoteSmartWorking);
        _ = builder.Property(e => e.AutoDeductMandatoryBreak);
        _ = builder.Property(e => e.BadgeIdentifier).HasMaxLength(120);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
