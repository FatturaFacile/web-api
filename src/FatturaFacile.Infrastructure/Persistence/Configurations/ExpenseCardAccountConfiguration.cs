// <copyright file="ExpenseCardAccountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseCardAccount"/> to the exm_card_accounts table.</summary>
public sealed class ExpenseCardAccountConfiguration : IEntityTypeConfiguration<ExpenseCardAccount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseCardAccount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_card_accounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.HolderName).HasMaxLength(200);
        _ = builder.Property(e => e.CardLast4).HasMaxLength(4);
        _ = builder.Property(e => e.Issuer).HasMaxLength(120);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
