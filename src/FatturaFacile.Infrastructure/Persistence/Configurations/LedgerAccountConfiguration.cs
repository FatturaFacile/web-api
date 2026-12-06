// <copyright file="LedgerAccountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LedgerAccount"/> to "chart_of_accounts". The legacy mirror columns of the Laravel table ("code" and "type")
/// are not kept: the account code and the account type hold the only copies.
/// </summary>
public sealed class LedgerAccountConfiguration : IEntityTypeConfiguration<LedgerAccount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LedgerAccount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("chart_of_accounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.CompanyId);
        _ = builder.Property(a => a.AccountCode).HasMaxLength(LedgerAccount.CodeMaxLength).IsRequired();
        _ = builder.Property(a => a.Name).HasMaxLength(LedgerAccount.NameMaxLength).IsRequired();
        _ = builder.Property(a => a.Description).HasMaxLength(LedgerAccount.DescriptionMaxLength);
        _ = builder.Property(a => a.AccountClass).HasMaxLength(LedgerAccount.ClassMaxLength).IsRequired();
        _ = builder.Property(a => a.AccountType).HasMaxLength(LedgerAccount.CodeMaxLength).IsRequired();
        _ = builder.Property(a => a.NormalBalance).HasMaxLength(LedgerAccount.CodeMaxLength).IsRequired();
        _ = builder.Property(a => a.Standard).HasMaxLength(LedgerAccount.CodeMaxLength).IsRequired();
        _ = builder.Property(a => a.ParentAccountId);
        _ = builder.Property(a => a.Level);
        _ = builder.Property(a => a.HierarchyPath);
        _ = builder.Property(a => a.Currency).HasMaxLength(LedgerAccount.CurrencyLength).IsRequired();
        _ = builder.Property(a => a.VatCodeId);
        _ = builder.Property(a => a.DefaultCostCenterId);
        _ = builder.Property(a => a.OpenItemsEnabled);
        _ = builder.Ignore(a => a.AllowedCurrencies);
        _ = builder.Property<List<string>>("_allowedCurrencies")
            .HasColumnName("allowed_currencies")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(a => a.IsPostable);
        _ = builder.Property(a => a.IsReconciliationAccount);
        _ = builder.Property(a => a.ReconciliationType).HasMaxLength(LedgerAccount.ReconciliationTypeMaxLength);
        _ = builder.Property(a => a.AllowsManualPosting);
        _ = builder.Property(a => a.IsCostCenterMandatory);
        _ = builder.Property(a => a.IsSystem);
        _ = builder.Property(a => a.IsActive);
        _ = builder.Property(a => a.TemplateCode).HasMaxLength(LedgerAccount.CodeMaxLength);
        _ = builder.Property(a => a.StatutoryCode).HasMaxLength(LedgerAccount.CodeMaxLength);
        _ = builder.Property(a => a.ReportingClass).HasMaxLength(LedgerAccount.CodeMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.AccountCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(a => new { a.TenantId, a.ParentAccountId });
        _ = builder.HasIndex(a => new { a.TenantId, a.AccountType });
    }
}
