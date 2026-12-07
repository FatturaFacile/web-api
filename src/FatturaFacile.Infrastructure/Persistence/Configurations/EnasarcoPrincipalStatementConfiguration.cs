// <copyright file="EnasarcoPrincipalStatementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EnasarcoPrincipalStatement"/> to the Laravel table "enasarco_principal_statements": one statement per tenant,
/// year, quarter, agent and agent type; the agent cannot be deleted while it has statements; the entry is cleared when deleted.
/// </summary>
public sealed class EnasarcoPrincipalStatementConfiguration : IEntityTypeConfiguration<EnasarcoPrincipalStatement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EnasarcoPrincipalStatement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("enasarco_principal_statements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.Year);
        _ = builder.Property(s => s.Quarter);
        _ = builder.Property(s => s.ContactId).IsRequired();
        _ = builder.Property(s => s.AgentType).HasMaxLength(EnasarcoPrincipalStatement.AgentTypeMaxLength).IsRequired();
        _ = builder.Property(s => s.Documents);
        _ = builder.Property(s => s.Commissions).HasPrecision(18, 2);
        _ = builder.Property(s => s.SubjectBefore).HasPrecision(18, 2);
        _ = builder.Property(s => s.SubjectBase).HasPrecision(18, 2);
        _ = builder.Property(s => s.AnnualCeiling).HasPrecision(18, 2);
        _ = builder.Property(s => s.RatePercent).HasPrecision(7, 2);
        _ = builder.Property(s => s.AgentSharePercent).HasPrecision(7, 2);
        _ = builder.Property(s => s.AgentWithheld).HasPrecision(18, 2);
        _ = builder.Property(s => s.PrincipalAmount).HasPrecision(18, 2);
        _ = builder.Property(s => s.TotalDue).HasPrecision(18, 2);
        _ = builder.Property(s => s.JournalEntryId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(s => s.ContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(s => s.JournalEntryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => new { s.TenantId, s.Year, s.Quarter, s.ContactId, s.AgentType }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
