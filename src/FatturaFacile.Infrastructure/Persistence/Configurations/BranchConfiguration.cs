// <copyright file="BranchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Branch"/> to "company_branch_locations"; the branch type keeps the Laravel enum values.
/// </summary>
public sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("company_branch_locations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(b => b.TenantId);
        _ = builder.Property(b => b.CompanyId);
        _ = builder.Property(b => b.BranchCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(b => b.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(b => b.BranchType)
            .HasMaxLength(64)
            .HasConversion(type => BranchTypeCodes.ToCode(type), code => BranchTypeCodes.FromCode(code));
        _ = builder.Property(b => b.CantonCode).HasMaxLength(2);
        _ = builder.Property(b => b.DefaultLanguage).HasMaxLength(5).IsRequired();
        _ = builder.Property(b => b.AddressStreet).HasMaxLength(255);
        _ = builder.Property(b => b.AddressCity).HasMaxLength(255);
        _ = builder.Property(b => b.AddressPostalCode).HasMaxLength(20);
        _ = builder.Property(b => b.AddressCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(b => b.IsActive);
        _ = builder.Property(b => b.IsHeadquarters);
        _ = builder.Property(b => b.BurReeEstablishmentId).HasMaxLength(30);
        _ = builder.Property(b => b.ZefixBranchUid).HasMaxLength(30);
        _ = builder.Property(b => b.QrIban).HasMaxLength(40);
        _ = builder.Property(b => b.BankAccountId);
        _ = builder.Property(b => b.ReaOfficeProvince).HasMaxLength(2);
        _ = builder.Property(b => b.ReaLocalUnitNumber).HasMaxLength(20);
        _ = builder.Property(b => b.SeparateVatActivityArt36Id);
        _ = builder.Property(b => b.DefaultWarehouseId);
        _ = builder.Property(b => b.DefaultBankAccountId);
        _ = builder.Property(b => b.DefaultGeoPriceListId);
        _ = builder.Property(b => b.LetterheadHeaderHtml).HasMaxLength(20000);
        _ = builder.Property(b => b.LetterheadFooterHtml).HasMaxLength(20000);
        _ = builder.Property(b => b.LogoMediaId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(b => b.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(b => b.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<SeparateVatActivityArt36>().WithMany().HasForeignKey(b => b.SeparateVatActivityArt36Id).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(b => new { b.TenantId, b.BranchCode }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
