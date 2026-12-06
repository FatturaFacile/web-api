// <copyright file="DomainExceptionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Exceptions;

public sealed class DomainExceptionTests
{
    [Fact]
    public void DefaultConstructor_UsesGenericMessageAndCode()
    {
        var exception = new ProbeException();

        Assert.Equal("A domain rule was violated.", exception.Message);
        Assert.Equal("domain_error", exception.Code);
        Assert.Empty(exception.Parameters);
        Assert.Null(exception.InnerException);
    }

    [Fact]
    public void MessageConstructor_KeepsMessage()
    {
        var exception = new ProbeException("custom");

        Assert.Equal("custom", exception.Message);
        Assert.Equal("domain_error", exception.Code);
    }

    [Fact]
    public void InnerExceptionConstructor_KeepsInner()
    {
        var inner = new InvalidOperationException("inner");

        var exception = new ProbeException("outer", inner);

        Assert.Same(inner, exception.InnerException);
        Assert.Equal("domain_error", exception.Code);
    }

    [Fact]
    public void CodeConstructor_WithoutParameters_UsesEmptyDictionary()
    {
        var exception = new ProbeException("some_code", "message", parameters: null);

        Assert.Equal("some_code", exception.Code);
        Assert.Empty(exception.Parameters);
    }

    [Fact]
    public void CodeConstructor_WithParameters_KeepsThem()
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["a"] = 1 };

        var exception = new ProbeException("some_code", "message", parameters);

        Assert.Same(parameters, exception.Parameters);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void CodeConstructor_BlankCode_Throws(string code) =>
        Assert.Throws<ArgumentException>(() => new ProbeException(code, "message", parameters: null));

    private sealed class ProbeException : DomainException
    {
        public ProbeException()
        {
        }

        public ProbeException(string message)
            : base(message)
        {
        }

        public ProbeException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public ProbeException(string code, string message, IReadOnlyDictionary<string, object?>? parameters)
            : base(code, message, parameters)
        {
        }
    }
}
