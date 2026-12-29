// <copyright file="ChildcareReferencePersonConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareReferencePerson"/> to the cc_reference_persons table.</summary>
public sealed class ChildcareReferencePersonConfiguration : IEntityTypeConfiguration<ChildcareReferencePerson>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareReferencePerson> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_reference_persons");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.FullNameProtected).IsRequired();
        _ = builder.Property(e => e.Relationship).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<ChildcareChild>().WithMany().HasForeignKey(e => e.ChildId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.PortalContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChildId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PortalContactId });
    }
}
