// <copyright file="BondedRegisterQueries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BondedWarehouses;

namespace FatturaFacile.Api.BondedWarehouses;

/// <summary>
/// Builds the list queries from the query string, for the lists and their exports.
/// </summary>
public static class BondedRegisterQueries
{
    /// <summary>Builds the MRN lot query.</summary>
    /// <param name="filter">The query string.</param>
    /// <returns>The query.</returns>
    public static ListMrnLotsQuery Lots(BondedMrnLotFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return new ListMrnLotsQuery(
            filter.Mrn,
            filter.Taric,
            filter.Origin,
            filter.Status,
            filter.AuthorizationId,
            filter.ProductId,
            filter.DeclarationType,
            filter.RegimeType,
            BondedWarehousesQuery.Flag(filter.HasBalance) ?? false,
            BondedWarehousesQuery.Page(filter.Page),
            BondedWarehousesQuery.PerPage(filter.PerPage));
    }

    /// <summary>Builds the guarantee ledger query.</summary>
    /// <param name="filter">The query string.</param>
    /// <returns>The query.</returns>
    public static ListCguLedgerQuery Ledger(BondedRegisterFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return new ListCguLedgerQuery(
            filter.AuthorizationId,
            filter.Direction,
            filter.DateFrom,
            filter.DateTo,
            BondedWarehousesQuery.Page(filter.Page),
            BondedWarehousesQuery.PerPage(filter.PerPage));
    }

    /// <summary>Builds the IVA register query.</summary>
    /// <param name="filter">The query string.</param>
    /// <returns>The query.</returns>
    public static ListVatRegisterQuery Register(BondedRegisterFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return new ListVatRegisterQuery(
            filter.AuthorizationId,
            filter.MovementType,
            filter.ProductId,
            filter.DateFrom,
            filter.DateTo,
            BondedWarehousesQuery.Page(filter.Page),
            BondedWarehousesQuery.PerPage(filter.PerPage));
    }

    /// <summary>Builds the audit log query.</summary>
    /// <param name="filter">The query string.</param>
    /// <returns>The query.</returns>
    public static ListAeoAuditsQuery Audits(BondedRegisterFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return new ListAeoAuditsQuery(
            filter.AuthorizationId,
            filter.AuditType,
            filter.DiscrepancyStatus,
            filter.DateFrom,
            filter.DateTo,
            BondedWarehousesQuery.Page(filter.Page),
            BondedWarehousesQuery.PerPage(filter.PerPage));
    }
}
