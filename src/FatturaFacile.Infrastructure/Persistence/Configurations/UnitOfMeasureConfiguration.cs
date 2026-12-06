// <copyright file="UnitOfMeasureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UnitOfMeasure"/> to "units_of_measure".
/// </summary>
public sealed class UnitOfMeasureConfiguration : IEntityTypeConfiguration<UnitOfMeasure>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UnitOfMeasure> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("units_of_measure");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(u => u.TenantId);
        _ = builder.Property(u => u.Code).HasMaxLength(UnitOfMeasure.CodeMaxLength).IsRequired();
        _ = builder.Property(u => u.Name).HasMaxLength(UnitOfMeasure.NameMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(u => u.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(u => new { u.TenantId, u.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
