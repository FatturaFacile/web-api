// <copyright file="AssociationProtocolEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationProtocolEntry"/>.</summary>
public sealed class AssociationProtocolEntryConfiguration : IEntityTypeConfiguration<AssociationProtocolEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationProtocolEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_protocol_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CorrespondentProtected).IsRequired();
        _ = builder.Property(e => e.Subject).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(100);
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255);
        _ = builder.Property(e => e.MimeType).HasMaxLength(120);
        _ = builder.Property(e => e.CancellationReason).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.SequentialNumber });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
