// <copyright file="FxRevaluationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FxRevaluation"/> to the Laravel table "gl_fx_revaluations".
/// </summary>
public sealed class FxRevaluationConfiguration : IEntityTypeConfiguration<FxRevaluation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxRevaluation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_fx_revaluations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RevaluationDate);
        _ = builder.Property(r => r.Side).HasMaxLength(FxRevaluationSides.MaxLength).IsRequired();
        _ = builder.Property(r => r.Currency).HasMaxLength(JournalLine.CurrencyLength).IsRequired();
        _ = builder.Property(r => r.AccountId).IsRequired();
        _ = builder.Property(r => r.ClosingRate).HasPrecision(24, FxRevaluation.RateDecimals);
        _ = builder.Property(r => r.OpenAmount).HasPrecision(18, FxRevaluation.AmountDecimals);
        _ = builder.Property(r => r.BookValue).HasPrecision(18, FxRevaluation.AmountDecimals);
        _ = builder.Property(r => r.RevaluedValue).HasPrecision(18, FxRevaluation.AmountDecimals);
        _ = builder.Property(r => r.Difference).HasPrecision(18, FxRevaluation.AmountDecimals);
        _ = builder.Property(r => r.OpenItems);
        _ = builder.Property(r => r.JournalEntryId);
        _ = builder.Property(r => r.ReversalDate);
        _ = builder.Property(r => r.ImparityDeferred);
        _ = builder.Property(r => r.TreatmentApplied).HasMaxLength(JournalTypes.ClassifierMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(r => r.AccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => new { r.TenantId, r.RevaluationDate });
    }
}
