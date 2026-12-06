// <copyright file="StatementSchemeRowConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StatementSchemeRow"/> to "gl_statement_scheme_rows": the rows go with their scheme.
/// </summary>
public sealed class StatementSchemeRowConfiguration : IEntityTypeConfiguration<StatementSchemeRow>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatementSchemeRow> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_statement_scheme_rows");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.SchemeId);
        _ = builder.Property(r => r.Code).HasMaxLength(StatementSchemeRules.RowCodeMaxLength).IsRequired();
        _ = builder.Property(r => r.Label).HasMaxLength(StatementSchemeRules.LabelMaxLength).IsRequired();
        _ = builder.Property(r => r.SortOrder);
        _ = builder.Property(r => r.RowType).HasMaxLength(StatementSchemeRules.RowCodeMaxLength).IsRequired();
        _ = builder.Property(r => r.Sign);
        _ = builder.Property(r => r.AccountPrefixesJson).HasColumnName("account_prefixes").IsRequired();
        _ = builder.Property(r => r.FormulaJson).HasColumnName("formula").IsRequired();
        _ = builder.Ignore(r => r.AccountPrefixes);
        _ = builder.Ignore(r => r.Formula);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StatementScheme>().WithMany().HasForeignKey(r => r.SchemeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.SchemeId, r.SortOrder });
    }
}
