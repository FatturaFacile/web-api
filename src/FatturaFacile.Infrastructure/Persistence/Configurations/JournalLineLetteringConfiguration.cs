// <copyright file="JournalLineLetteringConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="JournalLineLettering"/> to the Laravel table "journal_line_letterings".
/// </summary>
public sealed class JournalLineLetteringConfiguration : IEntityTypeConfiguration<JournalLineLettering>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JournalLineLettering> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("journal_line_letterings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.JournalLineId).IsRequired();
        _ = builder.Property(l => l.AccountId).IsRequired();
        _ = builder.Property(l => l.LetteringCode).HasMaxLength(JournalLineLettering.CodeMaxLength).IsRequired();
        _ = builder.Property(l => l.LetteredOn);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.LetteringCode });
        _ = builder.HasIndex(l => l.JournalLineId);
    }
}
