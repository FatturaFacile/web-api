// <copyright file="WhatIfScenarioConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WhatIfScenario"/> to the Laravel table "lp_scenarios".</summary>
public sealed class WhatIfScenarioConfiguration : IEntityTypeConfiguration<WhatIfScenario>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WhatIfScenario> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lp_scenarios");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.LeversJson).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Name });
    }
}
