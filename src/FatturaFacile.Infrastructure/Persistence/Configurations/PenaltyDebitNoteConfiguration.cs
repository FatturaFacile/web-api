// <copyright file="PenaltyDebitNoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PenaltyDebitNote"/> to the Laravel table "collection_penalty_debit_notes".
/// </summary>
public sealed class PenaltyDebitNoteConfiguration : IEntityTypeConfiguration<PenaltyDebitNote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PenaltyDebitNote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collection_penalty_debit_notes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.NoteNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(16, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.NoteNumber }).IsUnique();
    }
}
