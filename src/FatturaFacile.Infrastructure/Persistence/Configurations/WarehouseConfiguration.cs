// <copyright file="WarehouseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Warehouse"/> to "warehouses". The company has no foreign key (it is a plain scoping column, as in
/// Laravel); the address is a JSON text column.
/// </summary>
public sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("warehouses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(w => w.TenantId);
        _ = builder.Property(w => w.CompanyId);
        _ = builder.Property(w => w.Code).HasMaxLength(Warehouse.CodeMaxLength).IsRequired();
        _ = builder.Property(w => w.Name).HasMaxLength(Warehouse.NameMaxLength).IsRequired();
        _ = builder.Property(w => w.Address)
            .HasConversion(
                value => AddressText(value),
                text => ReadAddress(text),
                new ValueComparer<JsonElement?>(
                    (left, right) => string.Equals(AddressText(left), AddressText(right), StringComparison.Ordinal),
                    value => StringComparer.Ordinal.GetHashCode(AddressText(value) ?? string.Empty),
                    value => value));
        _ = builder.Property(w => w.IsPrimary);
        _ = builder.Property(w => w.WarehouseType).HasMaxLength(64).IsRequired();
        _ = builder.Property(w => w.AssignedUserId);
        _ = builder.Property(w => w.IsActive);
        _ = builder.Property(w => w.PickingStrategy).HasMaxLength(64);
        _ = builder.Property(w => w.IsVirtual);
        _ = builder.Property(w => w.OwnerContactId);
        _ = builder.Property(w => w.City).HasMaxLength(255);
        _ = builder.Property(w => w.PostalCode).HasMaxLength(20);
        _ = builder.Property(w => w.Country).HasMaxLength(100);
        _ = builder.Property(w => w.LegalOwnerType).HasMaxLength(64).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(w => w.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(w => w.OwnerContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(w => w.Code);
        _ = builder.HasIndex(w => w.CompanyId);
    }

    private static string? AddressText(JsonElement? value) => value?.GetRawText();

    private static JsonElement? ReadAddress(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }
}
