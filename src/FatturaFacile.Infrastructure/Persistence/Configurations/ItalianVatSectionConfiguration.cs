// <copyright file="ItalianVatSectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatSection"/> to the Laravel table "it_vat_sections".
/// </summary>
public sealed class ItalianVatSectionConfiguration : IEntityTypeConfiguration<ItalianVatSection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianVatSection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_vat_sections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RegisterType).HasMaxLength(ItalianVatSection.TypeMaxLength).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(ItalianVatSection.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(ItalianVatSection.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.DocumentKind).HasMaxLength(ItalianVatSection.TypeMaxLength);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Ignore(e => e.IsGoodsRegister);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.RegisterType });
    }
}
