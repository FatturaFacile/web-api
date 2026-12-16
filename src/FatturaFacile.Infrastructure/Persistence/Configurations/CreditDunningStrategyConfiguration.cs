// <copyright file="CreditDunningStrategyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditDunningStrategy"/> to the Laravel table "credit_dunning_strategies".</summary>
public sealed class CreditDunningStrategyConfiguration : IEntityTypeConfiguration<CreditDunningStrategy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditDunningStrategy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_dunning_strategies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsDefault });
    }
}
