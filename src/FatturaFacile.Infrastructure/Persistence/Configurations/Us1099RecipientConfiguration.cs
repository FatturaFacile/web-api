// <copyright file="Us1099RecipientConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Us1099Recipient"/> to the Laravel table "us_1099_recipients": the payees of the 1099 information returns.
/// </summary>
public sealed class Us1099RecipientConfiguration : IEntityTypeConfiguration<Us1099Recipient>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Us1099Recipient> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("us_1099_recipients");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.Name).HasMaxLength(Us1099Recipient.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.BusinessName).HasMaxLength(Us1099Recipient.NameMaxLength);
        _ = builder.Property(e => e.TinType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Tin);
        _ = builder.Property(e => e.TinLast4).HasMaxLength(4);
        _ = builder.Property(e => e.AddressLine).HasMaxLength(Us1099Recipient.NameMaxLength);
        _ = builder.Property(e => e.City).HasMaxLength(Us1099Recipient.CityMaxLength);
        _ = builder.Property(e => e.State).HasMaxLength(2);
        _ = builder.Property(e => e.Zip).HasMaxLength(Us1099Recipient.ZipMaxLength);
        _ = builder.Property(e => e.DefaultForm).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IsExempt);
        _ = builder.Property(e => e.W9ReceivedOn);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name });
    }
}
