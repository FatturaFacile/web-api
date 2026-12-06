// <copyright file="ProcurementAgreementsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads the catalogues, the supplier agreements and the approval matrices of the procurement tests.
/// </summary>
public static class ProcurementAgreementsTestSupport
{
    public const string CatalogsRoot = ProcurementTestSupport.Root + "/catalogs";

    public const string ContractsRoot = ProcurementTestSupport.Root + "/contracts";

    public const string MatricesRoot = ProcurementTestSupport.Root + "/approval-matrices";

    public const string InvoiceMatricesRoot = "/api/v1/invoice-approvals/matrices";

    /// <summary>
    /// Formats a date relative to today (the call-off rules compare the order date with the current day).
    /// </summary>
    /// <param name="offsetDays">The number of days from today.</param>
    /// <returns>The date as "yyyy-MM-dd".</returns>
    public static string DateText(int offsetDays) =>
        DateOnly.FromDateTime(DateTime.UtcNow).AddDays(offsetDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static Task<Guid> AddCatalogAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, string partNumber = "PN-1", string name = "Item", Action<SupplierCatalog>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var catalog = new SupplierCatalog(supplierId, partNumber, name);
            catalog.AssignTenant(tenantId);
            configure?.Invoke(catalog);
            ctx.Set<SupplierCatalog>().Add(catalog);
            await ctx.SaveChangesAsync();
            return catalog.Id;
        });
    }

    public static Task<Guid> AddPriceAsync(this ApiFactory factory, Guid tenantId, Guid catalogId, decimal unitPrice, int validFromOffset, int? validToOffset = null, decimal minQuantity = 1m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var price = new SupplierPriceList(catalogId, "EUR", minQuantity, unitPrice, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(validFromOffset), validToOffset is { } to ? DateOnly.FromDateTime(DateTime.UtcNow).AddDays(to) : null);
            price.AssignTenant(tenantId);
            ctx.Set<SupplierPriceList>().Add(price);
            await ctx.SaveChangesAsync();
            return price.Id;
        });
    }

    public static Task<Guid> AddContractAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, string number = "C-1", int startOffset = -30, int endOffset = 300, Action<SupplierContract>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var contract = new SupplierContract(supplierId, number, "Master agreement", SupplierContractTypes.Framework, today.AddDays(startOffset), today.AddDays(endOffset));
            contract.AssignTenant(tenantId);
            configure?.Invoke(contract);
            ctx.Set<SupplierContract>().Add(contract);
            await ctx.SaveChangesAsync();
            return contract.Id;
        });
    }

    public static Task<Guid> AddContractLineAsync(this ApiFactory factory, Guid tenantId, Guid contractId, string description = "Bolts", decimal unitPrice = 10m, int validFromOffset = -30, Action<SupplierContractLine>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var line = new SupplierContractLine(contractId, description, unitPrice, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(validFromOffset));
            line.AssignTenant(tenantId);
            configure?.Invoke(line);
            ctx.Set<SupplierContractLine>().Add(line);
            await ctx.SaveChangesAsync();
            return line.Id;
        });
    }

    public static Task<Guid> AddMatrixAsync(this ApiFactory factory, Guid tenantId, string name, string alias = ApprovalMatrixTargets.PurchaseOrder, bool active = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var matrix = new ApprovalMatrix("M-" + Guid.NewGuid().ToString("N")[..8], name, ApprovalMatrixTargets.StoredType(alias));
            matrix.AssignTenant(tenantId);
            if (!active)
            {
                matrix.Deactivate();
            }

            ctx.Set<ApprovalMatrix>().Add(matrix);
            var tier = new ApprovalMatrixTier(matrix.Id, 1, ApproverTypes.Role, "admin");
            tier.AssignTenant(tenantId);
            tier.SetThresholds(100m, null, "EUR");
            ctx.Set<ApprovalMatrixTier>().Add(tier);
            await ctx.SaveChangesAsync();
            return matrix.Id;
        });
    }

    public static Task<bool> ContractExistsAsync(this ApiFactory factory, Guid contractId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<SupplierContract>().IgnoreQueryFilters().AnyAsync(c => c.Id == contractId && c.DeletedAt == null));
    }

    public static Task<(bool Active, bool Deleted)> MatrixStateAsync(this ApiFactory factory, Guid matrixId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var matrix = await ctx.Set<ApprovalMatrix>().IgnoreQueryFilters().SingleAsync(m => m.Id == matrixId);
            return (matrix.IsActive, matrix.IsDeleted);
        });
    }

    public static Task<(decimal Consumed, decimal? Released)> ContractUsageAsync(this ApiFactory factory, Guid contractId, Guid? lineId = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contract = await ctx.Set<SupplierContract>().IgnoreQueryFilters().SingleAsync(c => c.Id == contractId);
            decimal? released = lineId is { } id ? (await ctx.Set<SupplierContractLine>().IgnoreQueryFilters().SingleAsync(l => l.Id == id)).ReleasedQuantity : null;
            return (contract.ConsumedAmount, released);
        });
    }
}
