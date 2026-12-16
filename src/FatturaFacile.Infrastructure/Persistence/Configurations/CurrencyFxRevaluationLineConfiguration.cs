// <copyright file="CurrencyFxRevaluationLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the lines of the revaluations to "currency_fx_revaluation_lines".</summary>
public sealed class CurrencyFxRevaluationLineConfiguration : IEntityTypeConfiguration<CurrencyFxRevaluationLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CurrencyFxRevaluationLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("currency_fx_revaluation_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RevaluationId);
        _ = builder.Property(l => l.LineType).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(l => l.Reference).HasMaxLength(255);
        _ = builder.Property(l => l.AccountId);
        _ = builder.Property(l => l.CurrencyBalance).HasPrecision(18, 4);
        _ = builder.Property(l => l.BookValue).HasPrecision(15, 2);
        _ = builder.Property(l => l.ClosingRate).HasPrecision(18, 6);
        _ = builder.Property(l => l.RevaluedValue).HasPrecision(15, 2);
        _ = builder.Property(l => l.Difference).HasPrecision(15, 2);
        _ = builder.Property(l => l.Result).HasMaxLength(20).IsRequired();
        _ = builder.Property(l => l.Treatment).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CurrencyFxRevaluation>().WithMany().HasForeignKey(l => l.RevaluationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.RevaluationId);
    }
}
