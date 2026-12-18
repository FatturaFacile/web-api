// <copyright file="LmApprovalDelegationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmApprovalDelegation"/> to the lm_leave_approval_delegations table.</summary>
public sealed class LmApprovalDelegationConfiguration : IEntityTypeConfiguration<LmApprovalDelegation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmApprovalDelegation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_leave_approval_delegations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DelegatorUserId);
        _ = builder.Property(e => e.DelegateUserId);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.Reason).HasMaxLength(255);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.DelegatorUserId });
        _ = builder.HasIndex(e => new { e.TenantId, e.DelegateUserId });
    }
}
