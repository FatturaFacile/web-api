// <copyright file="DefaultPostingAccountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DefaultPostingAccount"/> to "gl_default_posting_accounts": one account per role and tenant, and an account that
/// serves a role cannot be deleted.
/// </summary>
public sealed class DefaultPostingAccountConfiguration : IEntityTypeConfiguration<DefaultPostingAccount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DefaultPostingAccount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_default_posting_accounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.Role).HasMaxLength(DefaultPostingAccount.RoleMaxLength).IsRequired();
        _ = builder.Property(d => d.AccountId).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(d => d.AccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(d => new { d.TenantId, d.Role }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
