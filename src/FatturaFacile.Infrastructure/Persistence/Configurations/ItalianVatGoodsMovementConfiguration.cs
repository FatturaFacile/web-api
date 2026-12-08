// <copyright file="ItalianVatGoodsMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatGoodsMovement"/> to the Laravel table "it_third_party_goods_movements".
/// </summary>
public sealed class ItalianVatGoodsMovementConfiguration : IEntityTypeConfiguration<ItalianVatGoodsMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianVatGoodsMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_third_party_goods_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SectionId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.ProtocolNumber);
        _ = builder.Property(e => e.PrintId);
        _ = builder.Property(e => e.MovementDate);
        _ = builder.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.Description).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 3);
        _ = builder.Property(e => e.Value).HasPrecision(15, 2);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(50);
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ItalianVatSection>().WithMany().HasForeignKey(e => e.SectionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ItalianVatRegisterPrint>().WithMany().HasForeignKey(e => e.PrintId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.SectionId, e.Year, e.ProtocolNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId, e.Description });
    }
}
