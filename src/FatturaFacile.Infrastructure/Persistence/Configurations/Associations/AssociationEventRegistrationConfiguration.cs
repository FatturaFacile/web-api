// <copyright file="AssociationEventRegistrationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationEventRegistration"/> to the assoc_event_registrations table.</summary>
public sealed class AssociationEventRegistrationConfiguration : IEntityTypeConfiguration<AssociationEventRegistration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationEventRegistration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_event_registrations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TicketCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationCourse>().WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationTicketType>().WithMany().HasForeignKey(e => e.TicketTypeId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.TicketCode).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CourseId, e.Status });
        _ = builder.HasIndex(e => e.MemberId);
    }
}
