// <copyright file="FiscalRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FiscalRule"/> to the Laravel table "fiscal_rules".
/// </summary>
public sealed class FiscalRuleConfiguration : IEntityTypeConfiguration<FiscalRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FiscalRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.Country).HasMaxLength(FiscalRule.CountryLength).IsRequired();
        _ = builder.Property(r => r.RuleType).HasMaxLength(FiscalRule.RuleTypeMaxLength).IsRequired();
        _ = builder.Property(r => r.Code).HasMaxLength(FiscalRule.CodeMaxLength).IsRequired();
        _ = builder.Property(r => r.ValueDecimal).HasPrecision(16, 6);
        _ = builder.Property(r => r.ValueJson).HasColumnName("value");
        _ = builder.Property(r => r.ValidFrom);
        _ = builder.Property(r => r.ValidTo);
        _ = builder.Property(r => r.IsActive);
        _ = builder.Property(r => r.LegalReference).HasMaxLength(FiscalRule.LegalReferenceMaxLength);
        _ = builder.Property(r => r.Notes).HasMaxLength(FiscalRule.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.Country, r.RuleType, r.Code, r.ValidFrom }, "fiscal_rules_lookup_idx");
        _ = builder.HasIndex(r => new { r.TenantId, r.Country, r.RuleType }, "fiscal_rules_tenant_idx");
    }
}
