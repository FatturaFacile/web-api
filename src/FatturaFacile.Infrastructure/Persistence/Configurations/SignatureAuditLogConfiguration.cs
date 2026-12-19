// <copyright file="SignatureAuditLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SignatureAuditLog"/> to the signature_audit_logs table.</summary>
public sealed class SignatureAuditLogConfiguration : IEntityTypeConfiguration<SignatureAuditLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SignatureAuditLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("signature_audit_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EnvelopeId);
        _ = builder.Property(e => e.RecipientId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.Event).HasMaxLength(40);
        _ = builder.Property(e => e.ActorType).HasMaxLength(20);
        _ = builder.Property(e => e.ActorId).HasMaxLength(64);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(500);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.Property(e => e.DocumentSha256).HasMaxLength(64);
        _ = builder.Property(e => e.Receipt);
        _ = builder.Property(e => e.TimestampToken);
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(64);
        _ = builder.Property(e => e.EntryHash).HasMaxLength(64);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.EnvelopeId, e.Sequence }).IsUnique();
    }
}
