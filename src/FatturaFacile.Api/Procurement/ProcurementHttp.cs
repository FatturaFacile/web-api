// <copyright file="ProcurementHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The request parsing and the response envelopes shared by the procurement controllers.
/// </summary>
public static class ProcurementHttp
{
    /// <summary>
    /// Builds the supplier listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListSuppliersQuery ReadSuppliers(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListSuppliersQuery(
            GridRequestReader.Read(query),
            Text(query, "search"),
            QueryFlags.Parse(Text(query, "avl_only")) ?? false,
            QueryGuids.Read(Text(query, "category_id")),
            Text(query, "sort"));
    }

    /// <summary>
    /// Builds the catalogue listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListSupplierCatalogsQuery ReadCatalogs(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListSupplierCatalogsQuery(GridRequestReader.Read(query), Text(query, "supplier_id"), Text(query, "internal_sku"));
    }

    /// <summary>
    /// Builds the price lookup query of a catalogue entry from the query string.
    /// </summary>
    /// <param name="id">The entry.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetSupplierCatalogPriceQuery ReadCatalogPrice(Guid id, IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new GetSupplierCatalogPriceQuery(id, Text(query, "quantity"), Text(query, "date"));
    }

    /// <summary>
    /// Builds the contract listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListSupplierContractsQuery ReadContracts(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListSupplierContractsQuery(GridRequestReader.Read(query), Text(query, "supplier_id"), Text(query, "status"));
    }

    /// <summary>
    /// Reads the goods receipts list: the grid protocol and the "purchase_order_id" filter (an invalid id matches nothing).
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListGoodsReceiptsQuery ReadReceipts(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListGoodsReceiptsQuery(GridRequestReader.Read(query), QueryGuids.Read(Text(query, "purchase_order_id")));
    }

    /// <summary>
    /// Reads the purchase returns list: the grid protocol.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListPurchaseReturnsQuery ReadReturns(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListPurchaseReturnsQuery(GridRequestReader.Read(query));
    }

    /// <summary>
    /// Builds the purchase order listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListProcurementOrdersQuery ReadOrders(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListProcurementOrdersQuery(GridRequestReader.Read(query), Text(query, "status"), Text(query, "supplier_id"), Text(query, "search"), Text(query, "sort"));
    }

    /// <summary>
    /// Reads the filters of the RFQ list.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListRfqsQuery ReadRfqs(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListRfqsQuery(
            GridRequestReader.Read(query),
            Text(query, "status"),
            Text(query, "buyer_user_id"),
            Text(query, "date_from"),
            Text(query, "date_to"),
            Text(query, "search"));
    }

    /// <summary>
    /// Wraps a grid result in the response envelope: a page, or the distinct values of a column.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="result">The grid result.</param>
    /// <param name="message">The message of a page.</param>
    /// <returns>The envelope.</returns>
    public static object Envelope<T>(GridResult<T> result, string message)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.IsValues ? ApiResponse.Values(result.Values!) : ApiResponse.Paged(result.Page!, message);
    }

    private static string? Text(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
}
