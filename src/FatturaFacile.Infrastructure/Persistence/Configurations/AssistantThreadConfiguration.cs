// <copyright file="AssistantThreadConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AssistantThread"/> to the assistant_threads table.
/// </summary>
public sealed class AssistantThreadConfiguration : IEntityTypeConfiguration<AssistantThread>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssistantThread> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assistant_threads");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(AssistantThread.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.LastMessageAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasIndex(e => e.UserId);
    }
}
