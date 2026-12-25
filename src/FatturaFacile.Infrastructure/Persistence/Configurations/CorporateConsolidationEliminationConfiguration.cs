// <copyright file="CorporateConsolidationEliminationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CorporateConsolidationElimination"/> to "consolidation_eliminations".</summary>
public sealed class CorporateConsolidationEliminationConfiguration : IEntityTypeConfiguration<CorporateConsolidationElimination>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CorporateConsolidationElimination> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("consolidation_eliminations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.IntercompanyTransactionId);
        _ = builder.Property(e => e.EliminationType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DebitAccountCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.CreditAccountCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 4);
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.HasOne<CorporateConsolidationRun>().WithMany().HasForeignKey(e => e.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
