// <copyright file="IdempotencyMiddlewareTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class IdempotencyMiddlewareTests
{
    private readonly Mock<IIdempotencyStore> _store = new();
    private readonly Guid _userId = Guid.CreateVersion7();
    private readonly TestCurrentUser _user;
    private readonly Mock<ITenantProvider> _tenant = new();
    private readonly Mock<IDateTimeProvider> _clock = new();

    public IdempotencyMiddlewareTests()
    {
        _user = new TestCurrentUser { UserId = _userId };
        _clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc));
    }

    [Theory]
    [InlineData("GET", "key", true)]
    [InlineData("POST", null, true)]
    [InlineData("POST", "key", false)]
    public async Task Bypasses_SafeRequestsRequestsWithoutKeyAndAnonymousUsers(string method, string? key, bool authenticated)
    {
        if (!authenticated)
        {
            _user.UserId = null;
        }

        var called = false;
        var middleware = new IdempotencyMiddleware(_ =>
        {
            called = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(CreateContext(method, key), _store.Object, _user, _tenant.Object, _clock.Object);

        Assert.True(called);
        _store.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("long")]
    public async Task InvalidKeys_AreRejected(string key)
    {
        var middleware = new IdempotencyMiddleware(_ => Task.CompletedTask);
        var value = string.Equals(key, "long", StringComparison.Ordinal) ? new string('k', 256) : key;

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => middleware.InvokeAsync(CreateContext("POST", value), _store.Object, _user, _tenant.Object, _clock.Object));

        Assert.Equal(IdempotencyMiddleware.InvalidKey, error.Code);
    }

    [Fact]
    public async Task FirstExecution_IsStoredAndExpiredRecordsAreReplaced()
    {
        var expired = new IdempotencyRecord(_userId, tenantId: null, "k", "POST", "/x", "h", _clock.Object.UtcNow.AddMinutes(-1));
        _store.Setup(s => s.FindAsync(_userId, "k", It.IsAny<CancellationToken>())).ReturnsAsync(expired);
        _store.Setup(s => s.TryBeginAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        IdempotencyRecord? completed = null;
        _store.Setup(s => s.CompleteAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>()))
            .Callback<IdempotencyRecord, CancellationToken>((r, _) => completed = r)
            .Returns(Task.CompletedTask);
        var middleware = new IdempotencyMiddleware(async context =>
        {
            context.Response.StatusCode = 201;
            context.Response.Headers.Location = "/x/1";
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(/*lang=json,strict*/ "{\"ok\":true}", context.RequestAborted);
        });
        var httpContext = CreateContext("POST", "k");

        await middleware.InvokeAsync(httpContext, _store.Object, _user, _tenant.Object, _clock.Object);

        _store.Verify(s => s.RemoveAsync(expired, It.IsAny<CancellationToken>()), Times.Once);
        Assert.NotNull(completed);
        Assert.Equal(201, completed.ResponseStatus);
        Assert.Equal("/x/1", completed.ResponseHeaders["Location"]);
        Assert.Equal(/*lang=json,strict*/ "{\"ok\":true}", completed.ResponseBody);
        Assert.Equal(/*lang=json,strict*/ "{\"ok\":true}", ReadBody(httpContext));
    }

    [Fact]
    public async Task ServerErrorsAndExceptions_AreNotStored()
    {
        _store.Setup(s => s.TryBeginAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var failing = new IdempotencyMiddleware(context =>
        {
            context.Response.StatusCode = 500;
            return Task.CompletedTask;
        });
        var throwing = new IdempotencyMiddleware(_ => throw new InvalidOperationException("boom"));

        await failing.InvokeAsync(CreateContext("POST", "a"), _store.Object, _user, _tenant.Object, _clock.Object);
        await Assert.ThrowsAsync<InvalidOperationException>(() => throwing.InvokeAsync(CreateContext("POST", "b"), _store.Object, _user, _tenant.Object, _clock.Object));

        _store.Verify(s => s.RemoveAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _store.Verify(s => s.CompleteAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ConcurrentExecutions_AreConflicts()
    {
        var context = CreateContext("POST", "k");
        var hash = IdempotencyMiddleware.ComputeHash("POST", "/api/v1/things", string.Empty, "{}");
        var running = new IdempotencyRecord(_userId, tenantId: null, "k", "POST", "/api/v1/things", hash, _clock.Object.UtcNow.AddHours(1));
        _store.Setup(s => s.FindAsync(_userId, "k", It.IsAny<CancellationToken>())).ReturnsAsync(running);
        var middleware = new IdempotencyMiddleware(_ => Task.CompletedTask);

        var inProgress = await Assert.ThrowsAsync<ConflictException>(() => middleware.InvokeAsync(context, _store.Object, _user, _tenant.Object, _clock.Object));

        _store.Setup(s => s.FindAsync(_userId, "k", It.IsAny<CancellationToken>())).ReturnsAsync((IdempotencyRecord?)null);
        _store.Setup(s => s.TryBeginAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var raced = await Assert.ThrowsAsync<ConflictException>(() => middleware.InvokeAsync(CreateContext("POST", "k"), _store.Object, _user, _tenant.Object, _clock.Object));

        Assert.Equal(IdempotencyMiddleware.InProgress, inProgress.Code);
        Assert.Equal(IdempotencyMiddleware.InProgress, raced.Code);
    }

    [Fact]
    public async Task CompletedRecords_AreReplayed()
    {
        var hash = IdempotencyMiddleware.ComputeHash("POST", "/api/v1/things", string.Empty, "{}");
        var done = new IdempotencyRecord(_userId, tenantId: null, "k", "POST", "/api/v1/things", hash, _clock.Object.UtcNow.AddHours(1));
        done.Complete(204, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), string.Empty);
        _store.Setup(s => s.FindAsync(_userId, "k", It.IsAny<CancellationToken>())).ReturnsAsync(done);
        var middleware = new IdempotencyMiddleware(_ => throw new InvalidOperationException("must not run"));
        var context = CreateContext("POST", "k");

        await middleware.InvokeAsync(context, _store.Object, _user, _tenant.Object, _clock.Object);

        Assert.Equal(204, context.Response.StatusCode);
        Assert.Equal("true", context.Response.Headers[IdempotencyMiddleware.ReplayedHeaderName].ToString());
    }

    [Fact]
    public async Task Arguments_AreValidated()
    {
        var middleware = new IdempotencyMiddleware(_ => Task.CompletedTask);
        var context = CreateContext("POST", "k");

        Assert.Throws<ArgumentNullException>(() => IdempotencyMiddleware.ComputeHash(null!, "/", string.Empty, string.Empty));
        Assert.Throws<ArgumentNullException>(() => IdempotencyMiddleware.ComputeHash("POST", null!, string.Empty, string.Empty));
        Assert.Throws<ArgumentNullException>(() => IdempotencyMiddleware.ComputeHash("POST", "/", null!, string.Empty));
        Assert.Throws<ArgumentNullException>(() => IdempotencyMiddleware.ComputeHash("POST", "/", string.Empty, null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => middleware.InvokeAsync(null!, _store.Object, _user, _tenant.Object, _clock.Object));
        await Assert.ThrowsAsync<ArgumentNullException>(() => middleware.InvokeAsync(context, null!, _user, _tenant.Object, _clock.Object));
        await Assert.ThrowsAsync<ArgumentNullException>(() => middleware.InvokeAsync(context, _store.Object, null!, _tenant.Object, _clock.Object));
        await Assert.ThrowsAsync<ArgumentNullException>(() => middleware.InvokeAsync(context, _store.Object, _user, null!, _clock.Object));
        await Assert.ThrowsAsync<ArgumentNullException>(() => middleware.InvokeAsync(context, _store.Object, _user, _tenant.Object, null!));
    }

    private static DefaultHttpContext CreateContext(string method, string? key)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = "/api/v1/things";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{}"));
        context.Response.Body = new MemoryStream();
        if (key is not null)
        {
            context.Request.Headers[IdempotencyMiddleware.HeaderName] = key;
        }

        return context;
    }

    private static string ReadBody(HttpContext context)
    {
        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body, Encoding.UTF8, leaveOpen: true);
        return reader.ReadToEnd();
    }
}
