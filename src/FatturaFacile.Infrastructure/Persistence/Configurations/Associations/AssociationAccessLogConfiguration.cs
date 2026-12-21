// <copyright file="AssociationAccessLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationAccessLog"/> to the assoc_access_logs table.
/// </summary>
public sealed class AssociationAccessLogConfiguration : IEntityTypeConfiguration<AssociationAccessLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationAccessLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_access_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Decision).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(40).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.OccurredAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.MemberId, e.OccurredAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.AreaId, e.OccurredAt });
    }
}
