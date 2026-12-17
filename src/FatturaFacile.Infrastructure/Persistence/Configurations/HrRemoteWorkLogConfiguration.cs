// <copyright file="HrRemoteWorkLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RemoteWorkLog"/>.</summary>
public sealed class HrRemoteWorkLogConfiguration : IEntityTypeConfiguration<RemoteWorkLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RemoteWorkLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_remote_work_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.DayFraction).HasPrecision(3, 1);
        _ = builder.Property(e => e.Source).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId, e.WorkDate });
    }
}
