// <copyright file="SbcCustomerDossierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcCustomerDossier"/> to "sbc_customer_dossiers". The tenant cascades on delete.
/// </summary>
public sealed class SbcCustomerDossierConfiguration : IEntityTypeConfiguration<SbcCustomerDossier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcCustomerDossier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_customer_dossiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.ParentDossierId).HasColumnName("parent_dossier_id");
        _ = builder.Property(e => e.ContactId).HasColumnName("contact_id");
        _ = builder.Property(e => e.CustomerCode).HasColumnName("customer_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CompanyName).HasColumnName("company_name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.HierarchyRole).HasColumnName("hierarchy_role").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Country).HasColumnName("country").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.UidNumber).HasColumnName("uid_number").HasMaxLength(255);
        _ = builder.Property(e => e.VatNumber).HasColumnName("vat_number").HasMaxLength(255);
        _ = builder.Property(e => e.FiscalCode).HasColumnName("fiscal_code").HasMaxLength(255);
        _ = builder.Property(e => e.SdiCode).HasColumnName("sdi_code").HasMaxLength(255);
        _ = builder.Property(e => e.PecEmail).HasColumnName("pec_email").HasMaxLength(255);
        _ = builder.Property(e => e.QrIban).HasColumnName("qr_iban").HasMaxLength(255);
        _ = builder.Property(e => e.Addresses).HasColumnName("addresses");
        _ = builder.Property(e => e.Contacts).HasColumnName("contacts");
        _ = builder.Property(e => e.CreditLimit).HasColumnName("credit_limit").HasPrecision(18, 2);
        _ = builder.Property(e => e.CurrentExposure).HasColumnName("current_exposure").HasPrecision(18, 2);
        _ = builder.Property(e => e.OverdueBalance).HasColumnName("overdue_balance").HasPrecision(18, 2);
        _ = builder.Property(e => e.InsolvencyStatus).HasColumnName("insolvency_status").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.RiskScore).HasColumnName("risk_score");
        _ = builder.Property(e => e.Summary360).HasColumnName("summary_360");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
