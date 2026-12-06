// <copyright file="UserBranchAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UserBranchAssignment"/> to "user_branch_assignments".
/// </summary>
public sealed class UserBranchAssignmentConfiguration : IEntityTypeConfiguration<UserBranchAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UserBranchAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("user_branch_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.UserId).IsRequired();
        _ = builder.Property(a => a.BranchId);
        _ = builder.Property(a => a.IsDefaultBranch);
        _ = builder.Property(a => a.CanViewAllBranches);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Branch>().WithMany().HasForeignKey(a => a.BranchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.TenantId, a.UserId });
    }
}
