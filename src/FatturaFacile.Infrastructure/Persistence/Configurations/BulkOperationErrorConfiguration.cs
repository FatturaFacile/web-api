// <copyright file="BulkOperationErrorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BulkOperationError"/>.</summary>
public sealed class BulkOperationErrorConfiguration : IEntityTypeConfiguration<BulkOperationError>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BulkOperationError> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bulk_operation_errors");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RawJson).IsRequired();
        _ = builder.Property(e => e.IssuesJson).IsRequired();
        _ = builder.HasIndex(e => new { e.BulkOperationId, e.RowNumber });
        _ = builder.HasOne<BulkOperation>().WithMany().HasForeignKey(e => e.BulkOperationId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
