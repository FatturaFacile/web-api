// <copyright file="ContactAddressConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContactAddress"/> to "contact_addresses".
/// </summary>
public sealed class ContactAddressConfiguration : IEntityTypeConfiguration<ContactAddress>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContactAddress> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contact_addresses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.ContactId).IsRequired();
        _ = builder.Property(a => a.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(a => a.Label).HasMaxLength(ContactAddress.LabelMaxLength);
        _ = builder.Property(a => a.RecipientName).HasMaxLength(ContactAddress.TextMaxLength);
        _ = builder.Property(a => a.IsDefault);
        _ = builder.Property(a => a.Notes);
        _ = builder.Property(a => a.Street).HasMaxLength(ContactAddress.TextMaxLength).IsRequired();
        _ = builder.Property(a => a.HouseNumber).HasMaxLength(ContactAddress.CodeMaxLength);
        _ = builder.Property(a => a.PostalCode).HasMaxLength(ContactAddress.CodeMaxLength).IsRequired();
        _ = builder.Property(a => a.City).HasMaxLength(ContactAddress.TextMaxLength).IsRequired();
        _ = builder.Property(a => a.StateCanton).HasMaxLength(ContactAddress.StateMaxLength);
        _ = builder.Property(a => a.Country).HasMaxLength(2).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(a => a.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.ContactId, a.Type });
    }
}
