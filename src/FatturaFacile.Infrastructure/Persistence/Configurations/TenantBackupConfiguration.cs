// <copyright file="TenantBackupConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TenantBackups;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TenantBackup"/> to the Laravel table "tenant_backups".
/// </summary>
public sealed class TenantBackupConfiguration : IEntityTypeConfiguration<TenantBackup>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantBackup> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_backups");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(b => b.TenantId);
        _ = builder.Property(b => b.UserId);
        _ = builder.Property(b => b.Filename).HasMaxLength(255).IsRequired();
        _ = builder.Property(b => b.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(b => b.FileSizeBytes);
        _ = builder.Property(b => b.ErrorMessage).HasMaxLength(1000);
        _ = builder.Property(b => b.CompletedAt);
        _ = builder.Ignore(b => b.IsCompleted);
        _ = builder.Ignore(b => b.IsSafetySnapshot);
        _ = builder.Ignore(b => b.StoragePath);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(b => b.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(b => new { b.TenantId, b.Status });
    }
}
