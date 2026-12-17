// <copyright file="HrProfileChangeRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ProfileChangeRequest"/>.</summary>
public sealed class HrProfileChangeRequestConfiguration : IEntityTypeConfiguration<ProfileChangeRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProfileChangeRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_profile_change_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.RequestedByUserId);
        _ = builder.Property(e => e.FieldGroup).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.ProposedPayload).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.ReviewedByUserId);
        _ = builder.Property(e => e.ReviewedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
