// <copyright file="CustomsDeclarationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsDeclaration"/> to the customs_goods_declarations table.</summary>
public sealed class CustomsDeclarationConfiguration : IEntityTypeConfiguration<CustomsDeclaration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsDeclaration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_goods_declarations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CustomsRegime).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TraderDeclarationNumber).HasMaxLength(22).IsRequired();
        _ = builder.Property(e => e.TraderReference).HasMaxLength(35);
        _ = builder.Property(e => e.Mrn).HasMaxLength(21);
        _ = builder.Property(e => e.MrnVersion);
        _ = builder.Property(e => e.DossierId);
        _ = builder.Property(e => e.ClearanceLocation);
        _ = builder.Property(e => e.DeclarationTime);
        _ = builder.Property(e => e.DeclarationKind);
        _ = builder.Property(e => e.Language).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.CustomsOfficeNumber).HasMaxLength(8);
        _ = builder.Property(e => e.DispatchCountry).HasMaxLength(2);
        _ = builder.Property(e => e.DestinationCountry).HasMaxLength(2);
        _ = builder.Property(e => e.TransportMode);
        _ = builder.Property(e => e.TransportationType);
        _ = builder.Property(e => e.TransportationCountry).HasMaxLength(2);
        _ = builder.Property(e => e.TransportationNumber).HasMaxLength(27);
        _ = builder.Property(e => e.TransportInContainer);
        _ = builder.Property(e => e.ContainerNumbers);
        _ = builder.Property(e => e.Incoterms).HasMaxLength(3);
        _ = builder.Property(e => e.InvoiceCurrencyType);
        _ = builder.Property(e => e.TotalGrossMass).HasPrecision(15, 3);
        _ = builder.Property(e => e.TotalNetMass).HasPrecision(15, 3);
        _ = builder.Property(e => e.TotalStatisticalValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalVatValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalPackages);
        _ = builder.Property(e => e.Gateway).HasMaxLength(20);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.AcceptedAt);
        _ = builder.Property(e => e.DeclaredOn);
        _ = builder.Property(e => e.RejectionReason);
        _ = builder.Property(e => e.TransitDocumentType).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.TransitGuaranteeReference).HasMaxLength(35);
        _ = builder.Property(e => e.TransitDepartureOffice).HasMaxLength(8);
        _ = builder.Property(e => e.TransitDestinationOffice).HasMaxLength(8);
        _ = builder.Property(e => e.TransitDeadlineOn);
        _ = builder.Property(e => e.TransitDischargedAt);
        _ = builder.Property(e => e.BorderCrossing).HasMaxLength(60);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DeliveryNote>().WithMany().HasForeignKey(e => e.DeliveryNoteId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ConsignorContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ConsigneeContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ImporterContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.TraderDeclarationNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.Mrn });
        _ = builder.HasIndex(e => new { e.TenantId, e.DossierId });
    }
}
