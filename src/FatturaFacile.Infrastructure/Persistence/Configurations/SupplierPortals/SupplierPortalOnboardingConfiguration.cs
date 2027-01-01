// <copyright file="SupplierPortalOnboardingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierPortalOnboarding"/> to "sp_onboardings".</summary>
public sealed class SupplierPortalOnboardingConfiguration : IEntityTypeConfiguration<SupplierPortalOnboarding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierPortalOnboarding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_onboardings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.InvitationEmail).HasMaxLength(255);
        _ = builder.Property(e => e.InvitedAt);
        _ = builder.Property(e => e.InvitedBy);
        _ = builder.Property(e => e.ReviewStartedAt);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecisionNotes).HasMaxLength(2000);
        _ = builder.Property(e => e.StatusReason).HasMaxLength(2000);
        _ = builder.Property(e => e.Registration).HasMaxLength(4000);
        _ = builder.Property(e => e.RegistrationSubmittedAt);
        _ = builder.Property(e => e.DocumentsSubmittedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
