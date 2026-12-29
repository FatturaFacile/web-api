// <copyright file="AssociationMemberConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationMember"/> to the assoc_members table.
/// </summary>
public sealed class AssociationMemberConfiguration : IEntityTypeConfiguration<AssociationMember>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMember> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_members");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TaxCodeHash).HasMaxLength(64);

        // Personal and health data are stored protected; the columns keep their plain names.
        _ = builder.Property(e => e.BirthDateProtected).HasColumnName("birth_date");
        _ = builder.Property(e => e.BirthPlaceProtected).HasColumnName("birth_place");
        _ = builder.Property(e => e.GenderProtected).HasColumnName("gender");
        _ = builder.Property(e => e.TaxCodeProtected).HasColumnName("tax_code");
        _ = builder.Property(e => e.IdentityDocumentProtected).HasColumnName("identity_document");
        _ = builder.Property(e => e.HealthNotesProtected).HasColumnName("health_notes");
        _ = builder.Property(e => e.AllergiesProtected).HasColumnName("allergies");
        _ = builder.Property(e => e.EmergencyContactProtected).HasColumnName("emergency_contact");
        _ = builder.Property(e => e.CustomFieldsProtected).HasColumnName("custom_fields_json");
        _ = builder.Property(e => e.InternalNotesProtected).HasColumnName("internal_notes");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
        _ = builder.HasIndex(e => new { e.TenantId, e.TaxCodeHash }).IsUnique().HasFilter("deleted_at IS NULL AND tax_code_hash IS NOT NULL");
    }
}
