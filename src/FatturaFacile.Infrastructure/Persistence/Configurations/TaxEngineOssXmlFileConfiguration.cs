// <copyright file="TaxEngineOssXmlFileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxEngineOssXmlFile"/> to the tax_engine_oss_xml_files table.</summary>
public sealed class TaxEngineOssXmlFileConfiguration : IEntityTypeConfiguration<TaxEngineOssXmlFile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxEngineOssXmlFile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tax_engine_oss_xml_files");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FileName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.SchemaVersion).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Sha256Checksum).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.XsdValid);
        _ = builder.Property(e => e.XmlPayload).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
