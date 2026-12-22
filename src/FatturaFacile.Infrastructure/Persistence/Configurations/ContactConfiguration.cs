// <copyright file="ContactConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Contact"/> to "contacts".
/// </summary>
public sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contacts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Ignore(c => c.DisplayName);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(c => c.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(c => c.LegalType).HasMaxLength(20);
        _ = builder.Property(c => c.CompanyName).HasMaxLength(Contact.CompanyNameMaxLength);
        _ = builder.Property(c => c.FirstName).HasMaxLength(Contact.PersonNameMaxLength);
        _ = builder.Property(c => c.LastName).HasMaxLength(Contact.PersonNameMaxLength);
        _ = builder.Property(c => c.Email).HasMaxLength(Contact.EmailMaxLength);
        _ = builder.Property(c => c.Phone).HasMaxLength(Contact.PhoneMaxLength);
        _ = builder.Property(c => c.VatNumber).HasMaxLength(Contact.IdentifierMaxLength);
        _ = builder.Property(c => c.FiscalCode).HasMaxLength(Contact.IdentifierMaxLength);
        _ = builder.Property(c => c.UidNumber).HasMaxLength(Contact.IdentifierMaxLength);
        _ = builder.Property(c => c.EoriNumber).HasMaxLength(Contact.IdentifierMaxLength);
        _ = builder.Property(c => c.DefaultIncoterm).HasMaxLength(Contact.IncotermMaxLength);
        _ = builder.Property(c => c.SdiCode).HasMaxLength(Contact.SdiCodeMaxLength);
        _ = builder.Property(c => c.Pec).HasMaxLength(Contact.EmailMaxLength);
        _ = builder.Property(c => c.IsPublicAdministration);
        _ = builder.Property(c => c.IsHealthcareEntity);
        _ = builder.Property(c => c.IpaOfficeName).HasMaxLength(255);
        _ = builder.Property(c => c.IpaAdministrationName).HasMaxLength(255);
        _ = builder.Property(c => c.IpaStatus).HasMaxLength(50);
        _ = builder.Property(c => c.IpaVerifiedAt);
        _ = builder.Property(c => c.NsoEndpointId).HasMaxLength(100);
        _ = builder.Property(c => c.DocumentLanguage).HasMaxLength(5);
        _ = builder.Property(c => c.Iban).HasMaxLength(Contact.IbanMaxLength);
        _ = builder.Property(c => c.QrIban).HasMaxLength(Contact.IbanMaxLength);
        _ = builder.Property(c => c.PaymentTermsDays);
        _ = builder.Property(c => c.PriceListId);
        _ = builder.Property(c => c.PaymentTermId);
        _ = builder.Property(c => c.ParentId);
        _ = builder.Property(c => c.HierarchyType).HasMaxLength(Contact.HierarchyTypeMaxLength);
        _ = builder.Property(c => c.EbillRecipientId).HasMaxLength(100);
        _ = builder.Property(c => c.EbillStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(c => c.EbillChannelType).HasMaxLength(50);
        _ = builder.Property(c => c.EbillVerifiedAt);
        _ = builder.Property(c => c.EbillOptInPreferred);
        _ = builder.Property(c => c.FiscalVerifiedAt);
        _ = builder.Property(c => c.FiscalVerificationSource).HasMaxLength(Contact.ReaMaxLength);
        _ = builder.Property(c => c.RegistrySource).HasMaxLength(50);
        _ = builder.Property(c => c.ReaNumberProvince).HasMaxLength(Contact.ReaMaxLength);
        _ = builder.Property(c => c.ShareCapital).HasPrecision(18, 2);
        _ = builder.Property(c => c.LegalForm).HasMaxLength(30);
        _ = builder.Property(c => c.VatActiveStatus).HasMaxLength(30);
        _ = builder.Property(c => c.RegistryLastVerifiedAt);
        _ = builder.Property(c => c.PortalConsentAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PriceList>().WithMany().HasForeignKey(c => c.PriceListId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PaymentTerm>().WithMany().HasForeignKey(c => c.PaymentTermId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.HasIndex(c => c.Country);
        _ = builder.HasIndex(c => c.Email);
        _ = builder.HasIndex(c => c.FiscalCode);
        _ = builder.HasIndex(c => c.Type);
        _ = builder.HasIndex(c => c.UidNumber);
        _ = builder.HasIndex(c => c.VatNumber);
        _ = builder.HasIndex(c => c.ParentId);
        _ = builder.HasIndex(c => new { c.TenantId, c.VatNumber });
        _ = builder.HasIndex(c => new { c.TenantId, c.UidNumber });
        _ = builder.HasIndex(c => new { c.TenantId, c.LastName });
        _ = builder.HasIndex(c => new { c.TenantId, c.CreatedAt });
    }
}
