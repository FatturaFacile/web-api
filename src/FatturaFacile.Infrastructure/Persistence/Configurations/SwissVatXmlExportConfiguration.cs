// <copyright file="SwissVatXmlExportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissVat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SwissVatXmlExport"/> to the Laravel table "swiss_vat_xml_exports": the eCH-0217 files exported for a return.
/// </summary>
public sealed class SwissVatXmlExportConfiguration : IEntityTypeConfiguration<SwissVatXmlExport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SwissVatXmlExport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("swiss_vat_xml_exports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SwissVatReturnId);
        _ = builder.Property(e => e.AccountingMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PeriodLabel).HasMaxLength(SwissVatReturn.PeriodLabelMaxLength).IsRequired();
        _ = builder.Property(e => e.SchemaVersion).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(SwissVatXmlExport.FileNameMaxLength).IsRequired();
        _ = builder.Property(e => e.Sha256Checksum).HasMaxLength(SwissVatXmlExport.ChecksumLength).IsRequired();
        _ = builder.Property(e => e.XsdValid);
        _ = builder.Property(e => e.QuadraturaPassed);
        _ = builder.Property(e => e.ValidationErrorsJson).HasColumnName("validation_errors");
        _ = builder.Property(e => e.XmlPayload).IsRequired();
        _ = builder.Property(e => e.ExportedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SwissVatReturn>().WithMany().HasForeignKey(e => e.SwissVatReturnId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SwissVatReturnId });
    }
}
