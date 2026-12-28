// <copyright file="PersonalDataAccessLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PersonalDataAccessLog"/> to "personal_data_access_audit_logs": append only, one hash chain per tenant.</summary>
public sealed class PersonalDataAccessLogConfiguration : IEntityTypeConfiguration<PersonalDataAccessLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PersonalDataAccessLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("personal_data_access_audit_logs");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ChainKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(ChainedRecord.HashLength).IsRequired();
        _ = builder.Property(e => e.ImmutableHash).HasMaxLength(ChainedRecord.HashLength).IsRequired();
        _ = builder.Property(e => e.SubjectEntityType).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.SubjectEntityId).HasMaxLength(64);
        _ = builder.Property(e => e.Action).HasMaxLength(DataAccessActions.MaxLength).IsRequired();
        _ = builder.Property(e => e.TraceId).HasMaxLength(32);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.HasIndex(e => new { e.ChainKey, e.ChainSequence }).IsUnique().HasDatabaseName("pdal_chain_unique");
        _ = builder.HasIndex(e => new { e.TenantId, e.OccurredAt }).HasDatabaseName("pdal_occurred_index");
    }
}
