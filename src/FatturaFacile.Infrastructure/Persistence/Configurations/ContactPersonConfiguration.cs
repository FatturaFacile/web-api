// <copyright file="ContactPersonConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContactPerson"/> to "contact_persons".
/// </summary>
public sealed class ContactPersonConfiguration : IEntityTypeConfiguration<ContactPerson>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContactPerson> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contact_persons");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.ContactId).IsRequired();
        _ = builder.Property(p => p.FirstName).HasMaxLength(ContactPerson.NameMaxLength);
        _ = builder.Property(p => p.LastName).HasMaxLength(ContactPerson.NameMaxLength).IsRequired();
        _ = builder.Property(p => p.JobTitle).HasMaxLength(ContactPerson.NameMaxLength);
        _ = builder.Property(p => p.Role).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.Email).HasMaxLength(ContactPerson.EmailMaxLength);
        _ = builder.Property(p => p.Phone).HasMaxLength(ContactPerson.PhoneMaxLength);
        _ = builder.Property(p => p.Mobile).HasMaxLength(ContactPerson.PhoneMaxLength);
        _ = builder.Property(p => p.Language).HasMaxLength(ContactPerson.LanguageMaxLength);
        _ = builder.Property(p => p.IsPrimary);
        _ = builder.Property(p => p.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(p => p.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.ContactId, p.IsPrimary });
    }
}
