// <copyright file="IntercompanyRunWorkflowConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyRunWorkflow"/>.
/// </summary>
public sealed class IntercompanyRunWorkflowConfiguration : IEntityTypeConfiguration<IntercompanyRunWorkflow>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyRunWorkflow> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_run_workflows");
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.Version).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.RunId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
