// <copyright file="ArubaEsitoCommittenteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ArubaEsitoCommittente"/> to the aruba_esiti_committente table.</summary>
public sealed class ArubaEsitoCommittenteConfiguration : IEntityTypeConfiguration<ArubaEsitoCommittente>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ArubaEsitoCommittente> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aruba_esiti_committente");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ArubaTransmissionId);
        _ = builder.Property(e => e.Filename).HasMaxLength(255);
        _ = builder.Property(e => e.SdiId).HasMaxLength(60);
        _ = builder.Property(e => e.Esito).HasMaxLength(10);
        _ = builder.Property(e => e.Numero).HasMaxLength(60);
        _ = builder.Property(e => e.Anno);
        _ = builder.Property(e => e.Posizione);
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.Property(e => e.MessageId).HasMaxLength(190);
        _ = builder.Property(e => e.EsitoFilename).HasMaxLength(255);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(60);
        _ = builder.Property(e => e.ErrorDescription).HasMaxLength(500);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.LastCheckedAt);
        _ = builder.HasOne<ArubaTransmission>().WithMany().HasForeignKey(e => e.ArubaTransmissionId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.ArubaTransmissionId });
    }
}
