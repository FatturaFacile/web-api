// <copyright file="WorkflowDelegationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkflowDelegation"/>.</summary>
public sealed class WorkflowDelegationConfiguration : IEntityTypeConfiguration<WorkflowDelegation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowDelegation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_delegations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DelegatorUserId);
        _ = builder.Property(e => e.DelegateUserId);
        _ = builder.Property(e => e.Scope).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StartsAt);
        _ = builder.Property(e => e.EndsAt);
        _ = builder.Property(e => e.Reason).HasMaxLength(1000);
        _ = builder.Property(e => e.DocumentTypesJson).IsRequired();
        _ = builder.Property(e => e.AmountCap).HasPrecision(19, 4);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.DelegatorUserId, e.IsActive });
        _ = builder.HasIndex(e => new { e.TenantId, e.DelegateUserId, e.IsActive });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
