// <copyright file="SafetyDataSheetDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SafetyDataSheetDelivery"/> to "safety_data_sheet_deliveries".
/// </summary>
public sealed class SafetyDataSheetDeliveryConfiguration : IEntityTypeConfiguration<SafetyDataSheetDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SafetyDataSheetDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("safety_data_sheet_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.DeliveryNoteId).IsRequired();
        _ = builder.Property(d => d.SafetyDataSheetVersionId).IsRequired();
        _ = builder.Property(d => d.ContactId).IsRequired();
        _ = builder.Property(d => d.Email).HasMaxLength(SafetyDataSheetDelivery.EmailMaxLength);
        _ = builder.Property(d => d.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.Error).HasMaxLength(SafetyDataSheetDelivery.ErrorMaxLength);
        _ = builder.Property(d => d.SentAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DeliveryNote>().WithMany().HasForeignKey(d => d.DeliveryNoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SafetyDataSheetVersion>().WithMany().HasForeignKey(d => d.SafetyDataSheetVersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(d => d.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.DeliveryNoteId, d.SafetyDataSheetVersionId }).IsUnique();
    }
}
