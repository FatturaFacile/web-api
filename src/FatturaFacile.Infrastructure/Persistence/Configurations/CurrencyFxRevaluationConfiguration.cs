// <copyright file="CurrencyFxRevaluationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the period-end revaluations to "currency_fx_revaluations".</summary>
public sealed class CurrencyFxRevaluationConfiguration : IEntityTypeConfiguration<CurrencyFxRevaluation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CurrencyFxRevaluation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("currency_fx_revaluations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.PeriodEnd);
        _ = builder.Property(r => r.PeriodType).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.FunctionalCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(r => r.Currencies).HasConversion(PrivacyJsonConversions.StringListConverter, PrivacyJsonConversions.StringListComparer);
        _ = builder.Property(r => r.TotalGain).HasPrecision(15, 2);
        _ = builder.Property(r => r.TotalLoss).HasPrecision(15, 2);
        _ = builder.Property(r => r.NetResult).HasPrecision(15, 2);
        _ = builder.Property(r => r.DeferredGain).HasPrecision(15, 2);
        _ = builder.Property(r => r.ReserveAmount).HasPrecision(15, 2);
        _ = builder.Property(r => r.JournalEntryId);
        _ = builder.Property(r => r.ReversalJournalEntryId);
        _ = builder.Property(r => r.ReverseOn);
        _ = builder.Property(r => r.PostedAt);
        _ = builder.Property(r => r.PostedBy);
        _ = builder.Property(r => r.ReversedAt);
        _ = builder.Property(r => r.IdempotencyKey).HasMaxLength(CurrencyFxRevaluation.KeyMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.PeriodEnd, r.Status });
    }
}
