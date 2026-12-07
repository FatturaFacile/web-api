// <copyright file="ConsolidationGroupConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationGroup"/> to the Laravel table "gl_consolidation_groups". The name is unique among the live groups of the
/// tenant, checked when a group is saved; the synthetic account overrides are one JSON object.
/// </summary>
public sealed class ConsolidationGroupConfiguration : IEntityTypeConfiguration<ConsolidationGroup>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationGroup> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_groups");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(g => g.TenantId);
        _ = builder.Property(g => g.Name).HasMaxLength(ConsolidationGroup.NameMaxLength).IsRequired();
        _ = builder.Property(g => g.GroupCurrency).HasMaxLength(ConsolidationGroup.CurrencyLength).IsRequired();
        _ = builder.Property(g => g.TranslationReserveCode).HasMaxLength(ConsolidationGroup.CodeMaxLength).IsRequired();
        _ = builder.Property(g => g.ConsolidationDifferenceCode).HasMaxLength(ConsolidationGroup.CodeMaxLength).IsRequired();
        _ = builder.Property(g => g.EquityMethodResultCode).HasMaxLength(ConsolidationGroup.CodeMaxLength).IsRequired();
        _ = builder.Property(g => g.EquityMethodReserveCode).HasMaxLength(ConsolidationGroup.CodeMaxLength).IsRequired();
        _ = builder.Property(g => g.IsActive);
        _ = builder.Property(g => g.Notes).HasMaxLength(ConsolidationGroup.NotesMaxLength);
        _ = builder.Property(g => g.EliminationDifferencePolicy).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(g => g.GoodwillMethod).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(g => g.GoodwillAmortisationYears);
        _ = builder.Property(g => g.RequireAccountMapping);
        _ = builder.Ignore(g => g.SyntheticAccounts);
        _ = builder.Property<Dictionary<string, string>>("_syntheticAccounts")
            .HasColumnName("synthetic_accounts")
            .HasConversion(JsonColumnConversions.StringDictionaryConverter, JsonColumnConversions.StringDictionaryComparer);
        _ = builder.Property(g => g.DeferredTaxOnUnrealisedProfit);
        _ = builder.Property(g => g.UnrealisedProfitTaxRate).HasPrecision(18, ConsolidationGroup.RateDecimals);
        _ = builder.Property(g => g.FairValueFirstYearRule).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(g => g.GoodwillTranslation).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(g => g.NegativeGoodwillTreatment).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(g => g.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(g => g.TenantId);
        _ = builder.HasIndex(g => new { g.TenantId, g.Name });
    }
}
