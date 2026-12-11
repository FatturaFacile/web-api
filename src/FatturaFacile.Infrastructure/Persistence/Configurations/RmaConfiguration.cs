// <copyright file="RmaConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Rma"/> to the table "returns_rmas".
/// </summary>
public sealed class RmaConfiguration : IEntityTypeConfiguration<Rma>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Rma> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_rmas");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RmaNumber).HasMaxLength(Rma.NumberMaxLength).IsRequired();
        _ = builder.Property(r => r.ContactId);
        _ = builder.Property(r => r.InvoiceId);
        _ = builder.Property(r => r.SalesOrderId);
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(r => r.ReasonCode).HasMaxLength(ReturnReasonCode.CodeMaxLength).IsRequired();
        _ = builder.Property(r => r.RequestedOn);
        _ = builder.Property(r => r.WindowOverridden);
        _ = builder.Property(r => r.Notes).HasMaxLength(Rma.NotesMaxLength);
        _ = builder.Property(r => r.ApprovedAt);
        _ = builder.Property(r => r.ApprovedBy);
        _ = builder.Property(r => r.RejectedAt);
        _ = builder.Property(r => r.RejectionReason).HasMaxLength(Rma.NotesMaxLength);
        _ = builder.Property(r => r.ReceivedAt);
        _ = builder.Property(r => r.InspectedAt);
        _ = builder.Property(r => r.ResolvedAt);
        _ = builder.Property(r => r.ClosedAt);
        _ = builder.Property(r => r.ResolutionType).HasMaxLength(32);
        _ = builder.Property(r => r.RefundAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.CreditNoteReference).HasMaxLength(Rma.ReferenceMaxLength);
        _ = builder.Property(r => r.ResolutionNotes).HasMaxLength(Rma.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.RmaNumber }).IsUnique();
        _ = builder.HasIndex(r => new { r.TenantId, r.Status, r.RequestedOn });
        _ = builder.HasIndex(r => new { r.TenantId, r.ContactId });
        _ = builder.HasIndex(r => new { r.TenantId, r.ReasonCode });
    }
}
