// <copyright file="DocumentSequenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DocumentSequence"/> to "document_sequences" with a unique series per tenant, type and fiscal year
/// (the target of the "ON CONFLICT" of the series reservation).
/// </summary>
public sealed class DocumentSequenceConfiguration : IEntityTypeConfiguration<DocumentSequence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DocumentSequence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("document_sequences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.DocumentType).HasMaxLength(50).IsRequired();
        _ = builder.Property(s => s.FiscalYear);
        _ = builder.Property(s => s.Prefix).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.LastNumber);
        _ = builder.Property(s => s.Padding);
        _ = builder.Ignore(s => s.InUse);
        _ = builder.Ignore(s => s.NextNumber);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.DocumentType, s.FiscalYear }).IsUnique();
    }
}
