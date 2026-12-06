// <copyright file="UniqueConstraintViolationExceptionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Exceptions;

public sealed class UniqueConstraintViolationExceptionTests
{
    [Fact]
    public void DefaultConstructor_HasAMessageAndIsADomainException()
    {
        var exception = new UniqueConstraintViolationException();

        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        Assert.IsType<DomainException>(exception, exactMatch: false);
    }

    [Fact]
    public void MessageConstructor_KeepsTheMessageAndHasNoInnerException()
    {
        var exception = new UniqueConstraintViolationException("duplicate");

        Assert.Equal("duplicate", exception.Message);
        Assert.Null(exception.InnerException);
    }

    [Fact]
    public void InnerConstructor_KeepsTheExceptionOfTheDataStore()
    {
        var inner = new InvalidOperationException("UNIQUE");

        var exception = new UniqueConstraintViolationException("duplicate", inner);

        Assert.Same(inner, exception.InnerException);
    }

    [Fact]
    public void CodeConstructor_KeepsTheCodeAndTheParameters()
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = "2026-11" };

        var exception = new UniqueConstraintViolationException("custom", "duplicate", parameters);

        Assert.Equal(("custom", "duplicate"), (exception.Code, exception.Message));
        Assert.Equal("2026-11", exception.Parameters["period"]);
    }
}
