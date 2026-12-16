// <copyright file="DunningCaseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningCase"/> to the Laravel table "dc_cases".</summary>
public sealed class DunningCaseConfiguration : IEntityTypeConfiguration<DunningCase>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningCase> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_cases");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.ReceivableItemId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.CurrentLevel);
        _ = builder.Property(e => e.LastNoticeOn);
        _ = builder.Property(e => e.DeadlineOn);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ReceivableItemId }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });
    }
}
