// <copyright file="PrjRateCardConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjRateCard"/>.</summary>
public sealed class PrjRateCardConfiguration : IEntityTypeConfiguration<PrjRateCard>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjRateCard> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_rate_cards");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Role).HasMaxLength(100);
        _ = builder.Property(e => e.CostRate).HasPrecision(18, 2);
        _ = builder.Property(e => e.BillRate).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.UserId });
    }
}
