// <copyright file="Art36InternalTransferConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Art36InternalTransfer"/> to "art36_internal_transfers".</summary>
public sealed class Art36InternalTransferConfiguration : IEntityTypeConfiguration<Art36InternalTransfer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Art36InternalTransfer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("art36_internal_transfers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.FromActivityId);
        _ = builder.Property(t => t.ToActivityId);
        _ = builder.Property(t => t.BranchId);
        _ = builder.Property(t => t.SequenceId);
        _ = builder.Property(t => t.DocumentNumber).HasMaxLength(200).IsRequired();
        _ = builder.Property(t => t.TransferDate);
        _ = builder.Property(t => t.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(t => t.TaxableAmount).HasPrecision(15, 2);
        _ = builder.Property(t => t.VatRate).HasPrecision(5, 2);
        _ = builder.Property(t => t.VatAmount).HasPrecision(15, 2);
        _ = builder.Property(t => t.DeductionPercentage).HasPrecision(5, 2);
        _ = builder.Property(t => t.DeductibleVat).HasPrecision(15, 2);
        _ = builder.Property(t => t.SalesRegisterEntryId);
        _ = builder.Property(t => t.PurchaseRegisterEntryId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SeparateVatActivityArt36>().WithMany().HasForeignKey(t => t.FromActivityId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<SeparateVatActivityArt36>().WithMany().HasForeignKey(t => t.ToActivityId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Branch>().WithMany().HasForeignKey(t => t.BranchId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<SectionalDocumentSequence>().WithMany().HasForeignKey(t => t.SequenceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(t => new { t.TenantId, t.DocumentNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(t => new { t.TenantId, t.TransferDate });
    }
}
