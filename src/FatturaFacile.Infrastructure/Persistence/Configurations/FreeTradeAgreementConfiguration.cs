// <copyright file="FreeTradeAgreementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FreeTradeAgreement"/> to "free_trade_agreements". The table has a tenant column that is never
/// used: the rows are shared by every tenant.
/// </summary>
public sealed class FreeTradeAgreementConfiguration : IEntityTypeConfiguration<FreeTradeAgreement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FreeTradeAgreement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("free_trade_agreements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.Code).HasMaxLength(FreeTradeAgreement.CodeMaxLength).IsRequired();
        _ = builder.Ignore(a => a.Name);
        _ = builder.Property<Dictionary<string, string>>("_name")
            .HasColumnName("name")
            .HasConversion(JsonColumnConversions.StringDictionaryConverter, JsonColumnConversions.StringDictionaryComparer);
        _ = builder.Ignore(a => a.PartnerCountries);
        _ = builder.Property<List<string>>("_partnerCountries")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(a => a.ValueThresholdEur).HasPrecision(18, 2);
        _ = builder.Property(a => a.ValueThresholdChf).HasPrecision(18, 2);
        _ = builder.Ignore(a => a.ProofTypes);
        _ = builder.Property<List<string>>("_proofTypes")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(a => a.SupportsApprovedExporter);
        _ = builder.Property(a => a.SupportsRex);
        _ = builder.Ignore(a => a.DeclarationTemplates);
        _ = builder.Property<Dictionary<string, string>>("_declarationTemplates")
            .HasConversion(JsonColumnConversions.StringDictionaryConverter, JsonColumnConversions.StringDictionaryComparer);
        _ = builder.Ignore(a => a.DeclarationTemplatesNoAuth);
        _ = builder.Property<Dictionary<string, string>>("_declarationTemplatesNoAuth")
            .HasConversion(JsonColumnConversions.StringDictionaryConverter, JsonColumnConversions.StringDictionaryComparer);
        _ = builder.Property(a => a.Notes);
        _ = builder.Property(a => a.IsActive);

        _ = builder.HasIndex(a => a.Code).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
