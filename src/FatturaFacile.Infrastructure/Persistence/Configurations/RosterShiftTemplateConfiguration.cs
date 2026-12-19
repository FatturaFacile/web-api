// <copyright file="RosterShiftTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RosterShiftTemplate"/> to the roster_shift_templates table.</summary>
public sealed class RosterShiftTemplateConfiguration : IEntityTypeConfiguration<RosterShiftTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RosterShiftTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("roster_shift_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(32);
        _ = builder.Property(e => e.NameJson).HasColumnName("name");
        _ = builder.Property(e => e.StartTime);
        _ = builder.Property(e => e.EndTime);
        _ = builder.Property(e => e.BreakMinutes);
        _ = builder.Property(e => e.ColorHex).HasMaxLength(7);
        _ = builder.Property(e => e.NightSurchargeApplicable);
        _ = builder.Property(e => e.IsOnCall);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
