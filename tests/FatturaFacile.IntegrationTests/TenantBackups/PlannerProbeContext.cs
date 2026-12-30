// <copyright file="PlannerProbeContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.TenantBackups;

/// <summary>
/// A small model with the shapes the application model does not have: a table reached through its parent, a table
/// without any link to a tenant, a table in a schema and two tables that reference each other.
/// </summary>
internal sealed class PlannerProbeContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);
        _ = optionsBuilder.UseSqlite("DataSource=:memory:");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        Add(modelBuilder, "parents", tenant: true);
        _ = modelBuilder.SharedTypeEntity<Dictionary<string, object>>("children", b =>
        {
            _ = b.IndexerProperty<Guid>("Id");
            _ = b.IndexerProperty<Guid>("ParentId");
            _ = b.HasKey("Id");
            _ = b.ToTable("children");
            _ = b.HasOne("parents", navigationName: null).WithMany().HasForeignKey("ParentId");
        });
        Add(modelBuilder, "orphans", tenant: false);
        Add(modelBuilder, "things", tenant: true, schema: "extra");
        Add(modelBuilder, "lefts", tenant: true);
        Add(modelBuilder, "rights", tenant: true);
        Link(modelBuilder, "lefts", "rights", "RightId");
        Link(modelBuilder, "rights", "lefts", "LeftId");
    }

    private static void Add(ModelBuilder modelBuilder, string name, bool tenant, string? schema = null) =>
        _ = modelBuilder.SharedTypeEntity<Dictionary<string, object>>(name, b =>
        {
            _ = b.ToTable(name, schema);
            _ = b.IndexerProperty<Guid>("Id");
            if (tenant)
            {
                _ = b.IndexerProperty<Guid>("TenantId");
            }

            _ = b.HasKey("Id");
        });

    private static void Link(ModelBuilder modelBuilder, string from, string to, string column) =>
        _ = modelBuilder.SharedTypeEntity<Dictionary<string, object>>(from, b =>
        {
            _ = b.IndexerProperty<Guid?>(column);
            _ = b.HasOne(to, navigationName: null).WithMany().HasForeignKey(column);
        });
}
