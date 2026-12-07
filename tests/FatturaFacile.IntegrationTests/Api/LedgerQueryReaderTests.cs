// <copyright file="LedgerQueryReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LedgerQueryReaderTests
{
    [Fact]
    public void ReadString_TrimsTheValueAndReadsABlankOneAsMissing()
    {
        var reader = Reader(("name", "  value "), ("blank", "   "));

        Assert.Equal("value", reader.ReadString("name"));
        Assert.Null(reader.ReadString("blank"));
        Assert.Null(reader.ReadString("absent"));
    }

    [Fact]
    public void ReadGuid_ReadsTheDashedFormatAndKeepsAnErrorForAnythingElse()
    {
        var id = Guid.NewGuid();
        var reader = Reader(("id", id.ToString("D")), ("bad", id.ToString("N")));

        Assert.Equal(id, reader.ReadGuid("id"));
        Assert.Null(reader.ReadGuid("bad"));
        Assert.Null(reader.ReadGuid("absent"));
        Assert.Equal("The bad field must be a valid UUID.", Assert.Single(reader.Errors["bad"]));
    }

    [Fact]
    public void ReadInt_ReadsAnIntegerAndKeepsAnErrorForAnythingElse()
    {
        var reader = Reader(("year", "2026"), ("negative", "-5"), ("bad", "2026.5"));

        Assert.Equal(2026, reader.ReadInt("year"));
        Assert.Equal(-5, reader.ReadInt("negative"));
        Assert.Null(reader.ReadInt("bad"));
        Assert.Null(reader.ReadInt("absent"));
        Assert.Equal("The bad field must be an integer.", Assert.Single(reader.Errors["bad"]));
    }

    [Fact]
    public void ReadDecimal_ReadsANumberWithADotAndKeepsAnErrorForAnythingElse()
    {
        var reader = Reader(("credit", "12.50"), ("whole", "7"), ("comma", "1,5x"), ("bad", "abc"));

        Assert.Equal(12.5m, reader.ReadDecimal("credit"));
        Assert.Equal(7m, reader.ReadDecimal("whole"));
        Assert.Null(reader.ReadDecimal("bad"));
        Assert.Null(reader.ReadDecimal("comma"));
        Assert.Null(reader.ReadDecimal("absent"));
        Assert.Equal("The bad field must be a number.", Assert.Single(reader.Errors["bad"]));
        Assert.Equal("The comma field must be a number.", Assert.Single(reader.Errors["comma"]));
    }

    [Fact]
    public void ReadDecimal_RejectsANullName() =>
        Assert.Throws<ArgumentNullException>(() => Reader().ReadDecimal(null!));

    [Fact]
    public void ReadDate_ReadsAYearMonthDayAndKeepsAnErrorForAnythingElse()
    {
        var reader = Reader(("on", "2026-03-31"), ("bad", "31/03/2026"), ("competence_to", "x"));

        Assert.Equal(new DateOnly(2026, 3, 31), reader.ReadDate("on"));
        Assert.Null(reader.ReadDate("bad"));
        Assert.Null(reader.ReadDate("competence_to"));
        Assert.Null(reader.ReadDate("absent"));
        Assert.Equal("The bad field must match the format Y-m-d.", Assert.Single(reader.Errors["bad"]));
        Assert.Equal("The competence to field must match the format Y-m-d.", Assert.Single(reader.Errors["competence_to"]));
    }

    [Fact]
    public void ThrowIfInvalid_DoesNothingWithoutErrorsAndThrowsEveryErrorOtherwise()
    {
        var clean = Reader(("year", "2026"));
        _ = clean.ReadInt("year");
        var dirty = Reader(("year", "x"), ("id", "y"));
        _ = dirty.ReadInt("year");
        _ = dirty.ReadGuid("id");

        clean.ThrowIfInvalid();
        var error = Assert.Throws<RequestValidationException>(dirty.ThrowIfInvalid);

        Assert.Equal(["id", "year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Constructor_RejectsANullQueryAndTheReadersRejectANullName()
    {
        Assert.Throws<ArgumentNullException>(() => new LedgerQueryReader(null!));
        var reader = Reader();
        Assert.Throws<ArgumentNullException>(() => reader.ReadGuid(null!));
        Assert.Throws<ArgumentNullException>(() => reader.ReadInt(null!));
        Assert.Throws<ArgumentNullException>(() => reader.ReadDate(null!));
    }

    private static LedgerQueryReader Reader(params (string Key, string Value)[] pairs) =>
        new(new QueryCollection(pairs.ToDictionary(p => p.Key, p => new StringValues(p.Value), StringComparer.Ordinal)));
}
