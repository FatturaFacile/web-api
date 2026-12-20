// <copyright file="ItalianPayrollDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ItalianPayrollDocument"/> to the ipp_documents table.</summary>
public sealed class ItalianPayrollDocumentConfiguration : IEntityTypeConfiguration<ItalianPayrollDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianPayrollDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ipp_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Kind).HasMaxLength(30);
        _ = builder.Property(e => e.Disk).HasMaxLength(30);
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.Sha256).HasMaxLength(64);
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
