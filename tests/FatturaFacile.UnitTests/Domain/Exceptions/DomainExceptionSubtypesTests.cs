// <copyright file="DomainExceptionSubtypesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Exceptions;

public sealed class DomainExceptionSubtypesTests
{
    private static readonly Dictionary<string, object?> SampleParameters = new(StringComparer.Ordinal) { ["field"] = "value" };

    [Fact]
    public void BusinessRuleViolation_Constructors_SetCodeMessageAndInner()
    {
        var inner = new InvalidOperationException("inner");

        var byDefault = new BusinessRuleViolationException();
        var byMessage = new BusinessRuleViolationException("msg");
        var byInner = new BusinessRuleViolationException("msg", inner);
        var byCode = new BusinessRuleViolationException("rule_code", "msg", SampleParameters);
        var byCodeOnly = new BusinessRuleViolationException("rule_code", "msg");

        Assert.Equal("business_rule_violation", byDefault.Code);
        Assert.Equal("A business rule was violated.", byDefault.Message);
        Assert.Equal("business_rule_violation", byMessage.Code);
        Assert.Equal("msg", byMessage.Message);
        Assert.Equal("domain_error", byInner.Code);
        Assert.Same(inner, byInner.InnerException);
        Assert.Equal("rule_code", byCode.Code);
        Assert.Same(SampleParameters, byCode.Parameters);
        Assert.Empty(byCodeOnly.Parameters);
    }

    [Fact]
    public void Conflict_Constructors_SetCodeMessageAndInner()
    {
        var inner = new InvalidOperationException("inner");

        var byDefault = new ConflictException();
        var byMessage = new ConflictException("msg");
        var byInner = new ConflictException("msg", inner);
        var byCode = new ConflictException("conflict_code", "msg", SampleParameters);

        Assert.Equal("The request conflicts with the current state of the resource.", byDefault.Message);
        Assert.Equal("domain_error", byDefault.Code);
        Assert.Equal("msg", byMessage.Message);
        Assert.Null(byMessage.InnerException);
        Assert.Same(inner, byInner.InnerException);
        Assert.Equal("conflict_code", byCode.Code);
        Assert.Same(SampleParameters, byCode.Parameters);
    }

    [Fact]
    public void EntityNotFound_Constructors_SetCodeMessageAndEmptyEntityName()
    {
        var inner = new InvalidOperationException("inner");

        var byDefault = new EntityNotFoundException();
        var byMessage = new EntityNotFoundException("msg");
        var byInner = new EntityNotFoundException("msg", inner);
        var byCode = new EntityNotFoundException("missing", "msg", SampleParameters);

        Assert.Equal("The requested resource was not found.", byDefault.Message);
        Assert.Equal(string.Empty, byDefault.EntityName);
        Assert.Null(byDefault.Key);
        Assert.Equal("msg", byMessage.Message);
        Assert.Same(inner, byInner.InnerException);
        Assert.Equal("missing", byCode.Code);
        Assert.Equal(string.Empty, byCode.EntityName);
        Assert.Null(byCode.Key);
    }

    [Fact]
    public void EntityNotFound_For_BuildsNotFoundWithEntityAndKey()
    {
        var key = Guid.NewGuid();

        var exception = EntityNotFoundException.For("Company", key);

        Assert.Equal("not_found", exception.Code);
        Assert.Equal("Company", exception.EntityName);
        Assert.Equal(key, exception.Key);
        Assert.Equal("Company", exception.Parameters["entity"]);
        Assert.Equal(key, exception.Parameters["key"]);
        Assert.Equal($"Company '{key}' was not found.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void EntityNotFound_For_BlankEntityName_Throws(string entityName) =>
        Assert.Throws<ArgumentException>(() => EntityNotFoundException.For(entityName, 1));

    [Fact]
    public void EntityNotFound_For_NullKey_Throws() =>
        Assert.Throws<ArgumentNullException>(() => EntityNotFoundException.For("Company", null!));

    [Fact]
    public void ForbiddenAccess_Constructors_SetCodeMessageAndInner()
    {
        var inner = new InvalidOperationException("inner");

        var byDefault = new ForbiddenAccessException();
        var byMessage = new ForbiddenAccessException("msg");
        var byInner = new ForbiddenAccessException("msg", inner);
        var byCode = new ForbiddenAccessException("custom_denied", "msg", SampleParameters);

        Assert.Equal(ForbiddenAccessException.PermissionDenied, byDefault.Code);
        Assert.Equal("This action is unauthorized.", byDefault.Message);
        Assert.Equal(ForbiddenAccessException.PermissionDenied, byMessage.Code);
        Assert.Equal("msg", byMessage.Message);
        Assert.Equal("domain_error", byInner.Code);
        Assert.Same(inner, byInner.InnerException);
        Assert.Equal("custom_denied", byCode.Code);
        Assert.Same(SampleParameters, byCode.Parameters);
    }
}
