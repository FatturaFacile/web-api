// <copyright file="ChildcareActivityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareActivity"/> to the cc_activities table.</summary>
public sealed class ChildcareActivityConfiguration : IEntityTypeConfiguration<ChildcareActivity>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareActivity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_activities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.MonthlyFee).HasPrecision(12, 2);
        _ = builder.Property(e => e.TaxRate).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Weekday });
    }
}
