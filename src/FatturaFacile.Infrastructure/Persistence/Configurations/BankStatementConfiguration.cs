// <copyright file="BankStatementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BankStatement"/> to "bank_statements".
/// </summary>
public sealed class BankStatementConfiguration : IEntityTypeConfiguration<BankStatement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BankStatement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bank_statements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.SourceFormat).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.AccountIban).HasMaxLength(BankAccount.IbanMaxLength).IsRequired();
        _ = builder.Property(s => s.StatementDate);
        _ = builder.Property(s => s.OpeningBalance).HasPrecision(18, 2);
        _ = builder.Property(s => s.ClosingBalance).HasPrecision(18, 2);
        _ = builder.Property(s => s.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(s => s.TotalEntries);
        _ = builder.Property(s => s.DuplicateLines);
        _ = builder.Property(s => s.TotalCredits).HasPrecision(18, 2);
        _ = builder.Property(s => s.TotalDebits).HasPrecision(18, 2);
        _ = builder.Property(s => s.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.ContentHash).HasMaxLength(BankStatement.HashLength);
        _ = builder.Property(s => s.BankAccountId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(s => s.BankAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => s.ContentHash);
        _ = builder.HasIndex(s => s.Status);
    }
}
