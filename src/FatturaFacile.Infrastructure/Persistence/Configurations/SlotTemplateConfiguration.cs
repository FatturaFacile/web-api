// <copyright file="SlotTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SlotTemplate"/> to the Laravel table "adv_slot_templates".
/// </summary>
public sealed class SlotTemplateConfiguration : IEntityTypeConfiguration<SlotTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SlotTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_slot_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StartTime).HasMaxLength(SlotTemplate.TimeMaxLength).IsRequired();
        _ = builder.Property(e => e.EndTime).HasMaxLength(SlotTemplate.TimeMaxLength).IsRequired();
        _ = builder.Property(e => e.WristbandColor).HasMaxLength(SlotTemplate.ColourMaxLength).IsRequired();
        _ = builder.Property(e => e.Weekdays).HasJsonListConversion();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.StartTime });
    }
}
