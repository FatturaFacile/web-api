// <copyright file="ErrorHandlingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Errors;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ErrorHandlingTests
{
    public static TheoryData<Exception, int, string> Exceptions => new()
    {
        { RequestValidationException.ForField("name", "Required."), 422, "validation_failed" },
        { new BadRequestException("bad", "Bad."), 400, "bad" },
        { new UnauthenticatedException(), 401, "unauthenticated" },
        { new ForbiddenAccessException("denied", "Denied."), 403, "denied" },
        { EntityNotFoundException.For("Company", Guid.Empty), 404, EntityNotFoundException.For("Company", Guid.Empty).Code },
        { new ConflictException("taken", "Taken."), 409, "taken" },
        { new UniqueConstraintViolationException("The record already exists.", innerException: null), 409, UniqueConstraintViolationException.ProblemCode },
        { new UniqueConstraintViolationException(), 409, UniqueConstraintViolationException.ProblemCode },
        { new ServiceUnavailableException("maintenance", "Later."), 503, "maintenance" },
        { new PaymentRequiredException("budget", "Spent."), 402, "budget" },
        { new PaymentRequiredException(), 402, "payment_required" },
        { new PaymentRequiredException("Spent."), 402, "payment_required" },
        { new PaymentRequiredException("Spent.", new InvalidOperationException("inner")), 402, "domain_error" },
        { new BusinessRuleViolationException("rule", "Rule."), 422, "rule" },
        { new BadHttpRequestException("Malformed.", 413), 413, ProblemMapper.BadRequest },
        { new InvalidOperationException("boom"), 500, ProblemMapper.ServerError },
    };

    [Theory]
    [MemberData(nameof(Exceptions), DisableDiscoveryEnumeration = true)]
    public void Mapper_MapsEveryExceptionFamily(Exception exception, int status, string code)
    {
        var problem = ProblemMapper.FromException(exception);

        Assert.Equal(status, problem.Status);
        Assert.Equal(code, problem.Code);
    }

    [Fact]
    public void Mapper_KeepsValidationErrorsAndRetryAfter()
    {
        var validation = ProblemMapper.FromException(RequestValidationException.ForField("name", "Required."));
        var unavailable = ProblemMapper.FromException(new ServiceUnavailableException("m", "Later.") { RetryAfterSeconds = 30 });

        Assert.Equal(["Required."], validation.Errors!["name"]);
        Assert.Equal(30, unavailable.RetryAfterSeconds);
        Assert.Throws<ArgumentNullException>(() => ProblemMapper.FromException(null!));
    }

    [Fact]
    public async Task Writer_FallsBackToEnglishWhenTranslationsAreUnavailable()
    {
        var translator = new Mock<ITranslator>();
        translator.Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("database down"));
        var (writer, captured) = CreateWriter(translator.Object);
        var context = new DefaultHttpContext();

        await writer.WriteAsync(context, new ProblemDescriptor(503, "maintenance", "Later.") { RetryAfterSeconds = 10 });

        Assert.Equal(503, context.Response.StatusCode);
        Assert.Equal("10", context.Response.Headers.RetryAfter.ToString());
        Assert.Equal("Service Unavailable", captured.Value!.ProblemDetails.Title);
        Assert.Equal("Later.", captured.Value.ProblemDetails.Detail);
        Assert.Equal("maintenance", captured.Value.ProblemDetails.Extensions["code"]);
    }

    [Fact]
    public async Task Writer_UsesTheRequestCultureAndValidationErrors()
    {
        var translator = new Mock<ITranslator>();
        translator.Setup(t => t.TranslateAsync("problems.validation_failed", LocaleCode.GermanSwitzerland, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Ungültig");
        var (writer, captured) = CreateWriter(translator.Object);
        var context = new DefaultHttpContext();
        context.Features.Set<IRequestCultureFeature>(new RequestCultureFeature(new RequestCulture("de-CH"), provider: null));
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["name"] = ["Required."] };

        await writer.WriteAsync(context, new ProblemDescriptor(422, "validation_failed", "Invalid.") { Errors = errors });

        var details = Assert.IsType<HttpValidationProblemDetails>(captured.Value!.ProblemDetails);
        Assert.Equal("Ungültig", details.Detail);
        Assert.Equal(["Required."], details.Errors["name"]);
    }

    [Fact]
    public async Task Writer_SkipsStartedResponsesAndRejectsNullArguments()
    {
        var (writer, captured) = CreateWriter(Mock.Of<ITranslator>());
        var context = new DefaultHttpContext();
        context.Features.Set<IHttpResponseFeature>(new StartedResponseFeature());

        await writer.WriteAsync(context, new ProblemDescriptor(500, "x", "y"));

        Assert.Null(captured.Value);
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(null!, new ProblemDescriptor(500, "x", "y")));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(context, null!));
    }

    [Theory]
    [InlineData(typeof(InvalidOperationException), 500)]
    [InlineData(typeof(ServiceUnavailableException), 503)]
    [InlineData(typeof(ConflictException), 409)]
    public async Task ExceptionHandler_WritesTheProblemOfAnyException(Type exceptionType, int status)
    {
        var (writer, _) = CreateWriter(Mock.Of<ITranslator>());
        var context = new DefaultHttpContext { RequestServices = new ServiceCollection().AddSingleton(writer).BuildServiceProvider() };
        var handler = new ProblemDetailsExceptionHandler(NullLogger<ProblemDetailsExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(context, (Exception)Activator.CreateInstance(exceptionType)!, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(status, context.Response.StatusCode);
        await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.TryHandleAsync(null!, new InvalidOperationException(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(async () => await handler.TryHandleAsync(context, null!, CancellationToken.None));
    }

    [Fact]
    public void InvalidModelState_BecomesASnakeCaseValidationProblem()
    {
        var actionContext = new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor());
        actionContext.ModelState.AddModelError("$.legalName", "Bad JSON.");
        actionContext.ModelState.AddModelError("Code", string.Empty);
        actionContext.ModelState.AddModelError(string.Empty, "Body required.");

        var result = Assert.IsType<ObjectResult>(InvalidModelStateResponseFactory.Create(actionContext));
        var details = Assert.IsType<HttpValidationProblemDetails>(result.Value);

        Assert.Equal(422, result.StatusCode);
        Assert.Equal(["Bad JSON."], details.Errors["legal_name"]);
        Assert.Equal(["The value is not valid."], details.Errors["code"]);
        Assert.Equal(["Body required."], details.Errors["body"]);
        Assert.Throws<ArgumentNullException>(() => InvalidModelStateResponseFactory.Create(null!));
        Assert.Throws<ArgumentNullException>(() => InvalidModelStateResponseFactory.NormalizeKey(null!));
    }

    [Fact]
    public void InvalidModelState_MergesKeysThatNameTheSameField()
    {
        var actionContext = new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor());
        actionContext.ModelState.AddModelError("$", "Not an object.");
        actionContext.ModelState.AddModelError("body", "The body field is required.");

        var result = Assert.IsType<ObjectResult>(InvalidModelStateResponseFactory.Create(actionContext));
        var details = Assert.IsType<HttpValidationProblemDetails>(result.Value);

        Assert.Equal(["Not an object.", "The body field is required."], details.Errors["body"].Order(StringComparer.Ordinal));
    }

    private static (ProblemResponseWriter Writer, StrongBox<ProblemDetailsContext> Captured) CreateWriter(ITranslator translator)
    {
        var captured = new StrongBox<ProblemDetailsContext>();
        var service = new Mock<IProblemDetailsService>();
        service.Setup(s => s.WriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(c => captured.Value = c)
            .Returns(ValueTask.CompletedTask);
        return (new ProblemResponseWriter(service.Object, translator), captured);
    }

    public sealed class StrongBox<T>
        where T : class
    {
        public T? Value { get; set; }
    }

    private sealed class StartedResponseFeature : HttpResponseFeature
    {
        public override bool HasStarted => true;
    }
}
