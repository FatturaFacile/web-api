// <copyright file="ContractObligationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ContractObligation"/> to the Laravel table "contract_obligations".
/// </summary>
public sealed class ContractObligationConfiguration : IEntityTypeConfiguration<ContractObligation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ContractObligation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("contract_obligations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(o => o.TenantId);
        _ = builder.Property(o => o.ContractKind).HasMaxLength(ContractAlert.ContractKindMaxLength).IsRequired();
        _ = builder.Property(o => o.ContractId).IsRequired();
        _ = builder.Property(o => o.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(o => o.Title).HasMaxLength(ContractObligation.TitleMaxLength).IsRequired();
        _ = builder.Property(o => o.Description).HasMaxLength(ContractObligation.DescriptionMaxLength);
        _ = builder.Property(o => o.ResponsibleParty).HasMaxLength(20).IsRequired();
        _ = builder.Property(o => o.OwnerUserId);
        _ = builder.Property(o => o.DueDate);
        _ = builder.Property(o => o.Amount).HasPrecision(18, 2);
        _ = builder.Property(o => o.Currency).HasMaxLength(ContractObligation.CurrencyLength);
        _ = builder.Property(o => o.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(o => o.RemindDaysBefore);
        _ = builder.Property(o => o.RemindedAt);
        _ = builder.Property(o => o.CompletedAt);
        _ = builder.Property(o => o.CompletedBy);
        _ = builder.Property(o => o.CompletionNote).HasMaxLength(ContractObligation.NoteMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(o => o.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(o => new { o.TenantId, o.ContractKind, o.ContractId });
        _ = builder.HasIndex(o => new { o.TenantId, o.Status, o.DueDate });
    }
}
