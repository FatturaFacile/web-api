// <copyright file="AccountingLedgerRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class AccountingLedgerRequestTests
{
    [Fact]
    public void ReadPage_ReadsTheFiltersAndThePage()
    {
        var query = AccountingLedgerRequest.ReadPage(Query(
            ("from_date", "2026-03-01"),
            ("to_date", "2026-03-31"),
            ("account_code", " 1100 "),
            ("source", "payments"),
            ("date_format", "european"),
            ("page", "2"),
            ("per_page", "25")));

        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "1100", "payments", "european", 2, 25), (query.FromDate.GetValueOrDefault(), query.ToDate.GetValueOrDefault(), query.AccountCode, query.Source, query.DateFormat, query.Page, query.PerPage));
    }

    [Fact]
    public void ReadPage_LeavesMissingValuesEmptyAndReportsWrongTypes()
    {
        var empty = AccountingLedgerRequest.ReadPage(Query());
        var error = Assert.Throws<RequestValidationException>(() => AccountingLedgerRequest.ReadPage(Query(("from_date", "x"), ("page", "y"))));

        Assert.Null(empty.FromDate);
        Assert.Null(empty.ToDate);
        Assert.Null(empty.Page);
        Assert.Null(empty.PerPage);
        Assert.Equal(["from_date", "page"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ReadExport_ReadsTheFiltersAndTheFormat()
    {
        var query = AccountingLedgerRequest.ReadExport(Query(("from_date", "2026-03-01"), ("to_date", "2026-03-31"), ("format", "json"), ("source", "invoices")));

        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "json", "invoices"), (query.FromDate.GetValueOrDefault(), query.ToDate.GetValueOrDefault(), query.Format, query.Source));
        Assert.Throws<RequestValidationException>(() => AccountingLedgerRequest.ReadExport(Query(("to_date", "x"))));
    }

    [Fact]
    public void ReadVendorAging_ReadsTheDayAndTheSupplier()
    {
        var supplier = Guid.NewGuid();

        var query = AccountingLedgerRequest.ReadVendorAging(Query(("as_of_date", "2026-03-01"), ("supplier_id", supplier.ToString("D"))));

        Assert.Equal((new DateOnly(2026, 3, 1), supplier), (query.AsOfDate.GetValueOrDefault(), query.SupplierId.GetValueOrDefault()));
        Assert.Null(AccountingLedgerRequest.ReadVendorAging(Query()).SupplierId);
        Assert.Throws<RequestValidationException>(() => AccountingLedgerRequest.ReadVendorAging(Query(("supplier_id", "nope"))));
    }

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));
}
