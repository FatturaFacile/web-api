// <copyright file="TechnicalErrorLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TechnicalErrorLog"/> to "system_technical_error_logs".</summary>
public sealed class TechnicalErrorLogConfiguration : IEntityTypeConfiguration<TechnicalErrorLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TechnicalErrorLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("system_technical_error_logs");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TraceId).HasMaxLength(32);
        _ = builder.Property(e => e.SpanId).HasMaxLength(16);
        _ = builder.Property(e => e.ServiceComponent).HasMaxLength(ServiceComponents.MaxLength).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(ErrorSeverities.MaxLength).IsRequired();
        _ = builder.Property(e => e.ExceptionClass).HasMaxLength(255);
        _ = builder.Property(e => e.Message).IsRequired();
        _ = builder.Property(e => e.RequestRoute).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.OccurredAt }).HasDatabaseName("stel_occurred_index");
        _ = builder.HasIndex(e => new { e.TenantId, e.TraceId }).HasDatabaseName("stel_trace_index");
    }
}
