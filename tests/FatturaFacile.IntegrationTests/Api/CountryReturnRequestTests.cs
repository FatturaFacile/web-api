// <copyright file="CountryReturnRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class CountryReturnRequestTests
{
    [Fact]
    public void ReadReturn_ReadsThePeriodAndTheCredit()
    {
        var query = CountryReturnRequest.ReadReturn("ustva", Query(("from", "2026-03-01"), ("to", "2026-03-31"), ("credit", "12.5")));

        Assert.Equal(("ustva", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 12.5m), (query.Form, query.From, query.To, query.Credit));
    }

    [Fact]
    public void ReadReturn_LeavesMissingValuesEmptyForTheValidator()
    {
        var query = CountryReturnRequest.ReadReturn("ca3", Query());

        Assert.Null(query.From);
        Assert.Null(query.To);
        Assert.Null(query.Credit);
    }

    [Fact]
    public void ReadReturn_ReportsWrongTypes()
    {
        var error = Assert.Throws<RequestValidationException>(() => CountryReturnRequest.ReadReturn("ustva", Query(("from", "01/03/2026"), ("credit", "x"))));

        Assert.Equal(["credit", "from"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ReadExport_ReadsThePeriodAndTheCredit()
    {
        var query = CountryReturnRequest.ReadExport("modelo-303", Query(("from", "2026-03-01"), ("to", "2026-03-31"), ("credit", "3")));

        Assert.Equal(("modelo-303", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 3m), (query.Form, query.From, query.To, query.Credit));
    }

    [Fact]
    public void ReadExport_ReportsWrongTypes() =>
        Assert.Throws<RequestValidationException>(() => CountryReturnRequest.ReadExport("ca3", Query(("to", "x"))));

    [Fact]
    public void ReadModelo390_ReadsTheYear()
    {
        Assert.Equal(2026, CountryReturnRequest.ReadModelo390(Query(("year", "2026"))).Year);
        Assert.Null(CountryReturnRequest.ReadModelo390(Query()).Year);
        Assert.Throws<RequestValidationException>(() => CountryReturnRequest.ReadModelo390(Query(("year", "abc"))));
    }

    [Fact]
    public void ReadDatev_ReadsThePeriodAndTheNumbers()
    {
        var query = CountryReturnRequest.ReadDatev(Query(("from", "2026-03-01"), ("to", "2026-03-31"), ("consultant_number", "4711"), ("client_number", "22"), ("account_length", "6")));

        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 4711, 22, 6), (query.From.GetValueOrDefault(), query.To.GetValueOrDefault(), query.ConsultantNumber, query.ClientNumber, query.AccountLength));
        Assert.Throws<RequestValidationException>(() => CountryReturnRequest.ReadDatev(Query(("consultant_number", "x"))));
    }

    [Fact]
    public void ReadSii_ReadsTheBookAndThePeriod()
    {
        var query = CountryReturnRequest.ReadSii("issued", Query(("from", "2026-03-01"), ("to", "2026-03-31")));

        Assert.Equal(("issued", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31)), (query.Type, query.From.GetValueOrDefault(), query.To.GetValueOrDefault()));
        Assert.Throws<RequestValidationException>(() => CountryReturnRequest.ReadSii("issued", Query(("from", "x"))));
    }

    private static QueryCollection Query(params (string Key, string Value)[] pairs) =>
        new(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal));
}
