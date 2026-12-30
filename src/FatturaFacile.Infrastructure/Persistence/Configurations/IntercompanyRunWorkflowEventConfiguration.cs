// <copyright file="IntercompanyRunWorkflowEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyRunWorkflowEvent"/>.
/// </summary>
public sealed class IntercompanyRunWorkflowEventConfiguration : IEntityTypeConfiguration<IntercompanyRunWorkflowEvent>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyRunWorkflowEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_run_workflow_events");
        _ = builder.Property(e => e.FromStatus).HasMaxLength(20);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(20);
        _ = builder.Property(e => e.Action).HasMaxLength(20);
        _ = builder.Property(e => e.Reason).HasMaxLength(500);
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
