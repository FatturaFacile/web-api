// <copyright file="AccountingTemplateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AccountingTemplate"/> to "accounting_templates": the localized maps, the parameters and the lines are kept as
/// JSON text. A system template has no tenant.
/// </summary>
public sealed class AccountingTemplateConfiguration : IEntityTypeConfiguration<AccountingTemplate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AccountingTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("accounting_templates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.Code).HasMaxLength(AccountingTemplateRules.CodeMaxLength).IsRequired();
        _ = builder.Property(t => t.Category).HasMaxLength(AccountingTemplateRules.ClassifierMaxLength).IsRequired();
        _ = builder.Property(t => t.JournalType).HasMaxLength(AccountingTemplateRules.ClassifierMaxLength).IsRequired();
        _ = builder.Property(t => t.LedgerType).HasMaxLength(AccountingTemplateRules.ClassifierMaxLength).IsRequired();
        _ = builder.Property(t => t.NamesJson).HasColumnName("names").IsRequired();
        _ = builder.Property(t => t.DescriptionsJson).HasColumnName("descriptions");
        _ = builder.Property(t => t.ParametersJson).HasColumnName("parameters").IsRequired();
        _ = builder.Property(t => t.LinesJson).HasColumnName("lines").IsRequired();
        _ = builder.Property(t => t.IsSystem);
        _ = builder.Property(t => t.IsActive);
        _ = builder.Ignore(t => t.Names);
        _ = builder.Ignore(t => t.Descriptions);
        _ = builder.Ignore(t => t.Parameters);
        _ = builder.Ignore(t => t.Lines);
        _ = builder.Ignore(t => t.HasRate);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => new { t.TenantId, t.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
