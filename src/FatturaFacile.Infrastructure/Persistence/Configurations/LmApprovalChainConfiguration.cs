// <copyright file="LmApprovalChainConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LmApprovalChain"/> to the lm_leave_approval_chains table.</summary>
public sealed class LmApprovalChainConfiguration : IEntityTypeConfiguration<LmApprovalChain>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LmApprovalChain> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lm_leave_approval_chains");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.LeaveType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Country).HasMaxLength(2);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.LeaveType, e.IsActive });
    }
}
