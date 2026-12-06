// <copyright file="SalesRepresentativeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesRepresentative"/> to "sales_representatives". The tenant cascades on delete, the team is cleared when
/// it is deleted.
/// </summary>
public sealed class SalesRepresentativeConfiguration : IEntityTypeConfiguration<SalesRepresentative>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesRepresentative> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_representatives");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.UserId);
        _ = builder.Property(r => r.RepCode).HasMaxLength(SalesRepresentative.ShortTextMaxLength).IsRequired();
        _ = builder.Property(r => r.Name).HasMaxLength(SalesRepresentative.ShortTextMaxLength).IsRequired();
        _ = builder.Property(r => r.Email).HasMaxLength(SalesRepresentative.ShortTextMaxLength);
        _ = builder.Property(r => r.Phone).HasMaxLength(SalesRepresentative.ShortTextMaxLength);
        _ = builder.Property(r => r.Territory).HasMaxLength(SalesRepresentative.ShortTextMaxLength);
        _ = builder.Property(r => r.DefaultCommissionRate).HasPrecision(18, 2);
        _ = builder.Property(r => r.IsActive);
        _ = builder.Property(r => r.SalesTeamId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesTeam>().WithMany().HasForeignKey(r => r.SalesTeamId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(r => r.UserId);
        _ = builder.HasIndex(r => r.SalesTeamId);
    }
}
