// <copyright file="ApplicationExceptionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.UnitTests.Application.Exceptions;

public sealed class ApplicationExceptionsTests
{
    private static readonly Dictionary<string, object?> SampleParameters = new(StringComparer.Ordinal) { ["x"] = 1 };

    [Fact]
    public void BadRequest_Constructors_SetCodeMessageAndInner()
    {
        var inner = new InvalidOperationException("inner");

        Assert.Equal("bad_request", new BadRequestException().Code);
        Assert.Equal("The request is not valid.", new BadRequestException().Message);
        Assert.Equal("bad_request", new BadRequestException("msg").Code);
        Assert.Equal("msg", new BadRequestException("msg").Message);
        Assert.Same(inner, new BadRequestException("msg", inner).InnerException);
        Assert.Equal("custom", new BadRequestException("custom", "msg", SampleParameters).Code);
        Assert.Same(SampleParameters, new BadRequestException("custom", "msg", SampleParameters).Parameters);
    }

    [Fact]
    public void Unauthenticated_Constructors_SetCodeMessageAndInner()
    {
        var inner = new InvalidOperationException("inner");

        Assert.Equal("unauthenticated", new UnauthenticatedException().Code);
        Assert.Equal("Unauthenticated.", new UnauthenticatedException().Message);
        Assert.Equal("unauthenticated", new UnauthenticatedException("msg").Code);
        Assert.Same(inner, new UnauthenticatedException("msg", inner).InnerException);
        Assert.Equal("custom", new UnauthenticatedException("custom", "msg", SampleParameters).Code);
    }

    [Fact]
    public void ServiceUnavailable_Constructors_UseDefaultRetryAfter()
    {
        var inner = new InvalidOperationException("inner");

        var byDefault = new ServiceUnavailableException();
        var byMessage = new ServiceUnavailableException("msg");
        var byInner = new ServiceUnavailableException("msg", inner);
        var byCode = new ServiceUnavailableException("custom", "msg", SampleParameters);

        Assert.Equal("service_unavailable", byDefault.Code);
        Assert.Equal("The service is temporarily unavailable.", byDefault.Message);
        Assert.Equal(ServiceUnavailableException.DefaultRetryAfterSeconds, byDefault.RetryAfterSeconds);
        Assert.Equal("service_unavailable", byMessage.Code);
        Assert.Same(inner, byInner.InnerException);
        Assert.Equal(ServiceUnavailableException.DefaultRetryAfterSeconds, byInner.RetryAfterSeconds);
        Assert.Equal("custom", byCode.Code);
        Assert.Equal(60, byCode.RetryAfterSeconds);
    }

    [Fact]
    public void ServiceUnavailable_RetryAfter_CanBeOverridden() =>
        Assert.Equal(5, new ServiceUnavailableException { RetryAfterSeconds = 5 }.RetryAfterSeconds);

    [Fact]
    public void RequestValidation_LegacyConstructors_HaveNoErrors()
    {
        var inner = new InvalidOperationException("inner");

        var byDefault = new RequestValidationException();
        var byMessage = new RequestValidationException("msg");
        var byInner = new RequestValidationException("msg", inner);
        var byCode = new RequestValidationException("custom", "msg", SampleParameters);

        Assert.Equal("The given data was invalid.", byDefault.Message);
        Assert.Empty(byDefault.Errors);
        Assert.Equal("msg", byMessage.Message);
        Assert.Same(inner, byInner.InnerException);
        Assert.Empty(byInner.Errors);
        Assert.Equal("custom", byCode.Code);
        Assert.Empty(byCode.Errors);
    }

    [Fact]
    public void RequestValidation_ErrorsConstructor_UsesValidationFailedCode()
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["name"] = ["required"] };

        var exception = new RequestValidationException(errors);

        Assert.Equal(RequestValidationException.ValidationFailed, exception.Code);
        Assert.Equal("The given data was invalid.", exception.Message);
        Assert.Same(errors, exception.Errors);
        Assert.Empty(exception.Parameters);
    }

    [Fact]
    public void RequestValidation_ErrorsConstructor_NullErrors_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new RequestValidationException((IReadOnlyDictionary<string, IReadOnlyList<string>>)null!));

    [Fact]
    public void RequestValidation_ForField_BuildsSingleFieldError()
    {
        var exception = RequestValidationException.ForField("tenant_id", "invalid");

        Assert.Equal(RequestValidationException.ValidationFailed, exception.Code);
        Assert.Equal(["invalid"], exception.Errors["tenant_id"]);
    }

    [Theory]
    [InlineData(" ", "message")]
    [InlineData("field", "")]
    public void RequestValidation_ForField_BlankArguments_Throw(string field, string message) =>
        Assert.Throws<ArgumentException>(() => RequestValidationException.ForField(field, message));
}
