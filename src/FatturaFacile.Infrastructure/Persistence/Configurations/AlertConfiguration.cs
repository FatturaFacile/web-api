// <copyright file="AlertConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Alert"/> to "alerts" (Laravel migration "create_alerts_loyalty_reminders_imports_tables").
/// </summary>
public sealed class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("alerts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.AlertableType).HasMaxLength(255);
        _ = builder.Property(a => a.AlertableId);
        _ = builder.Property(a => a.Title).HasMaxLength(Alert.TitleMaxLength).IsRequired();
        _ = builder.Property(a => a.Message).HasMaxLength(Alert.MessageMaxLength);
        _ = builder.Property(a => a.Severity).HasMaxLength(20).IsRequired().HasDefaultValue(AlertSeverity.Info);
        _ = builder.Property(a => a.StartsAt);
        _ = builder.Property(a => a.EndsAt);
        _ = builder.Property(a => a.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.IsActive });
        _ = builder.HasIndex(a => new { a.AlertableType, a.AlertableId });
        _ = builder.HasIndex(a => a.CreatedBy);
    }
}
