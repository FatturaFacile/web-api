// <copyright file="ItalianVatProRataRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItalianVatProRataRate"/> to the Laravel table "it_vat_pro_rata_rates".
/// </summary>
public sealed class ItalianVatProRataRateConfiguration : IEntityTypeConfiguration<ItalianVatProRataRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ItalianVatProRataRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("it_vat_pro_rata_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.DeductibleOperations).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalOperations).HasPrecision(15, 2);
        _ = builder.Property(e => e.ProvisionalPercentage);
        _ = builder.Property(e => e.DefinitivePercentage);
        _ = builder.Property(e => e.IsDefinitive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Year }).IsUnique();
    }
}
