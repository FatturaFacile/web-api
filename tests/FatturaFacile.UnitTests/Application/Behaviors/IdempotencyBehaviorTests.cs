// <copyright file="IdempotencyBehaviorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Behaviors;

public sealed class IdempotencyBehaviorTests
{
    private static readonly DateTime Now = new(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly string CommandPath = "mediatr/" + typeof(CreateCompanyCommand).FullName;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Mock<IIdempotencyStore> _store = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly RecordingLogger<IdempotencyBehavior<CreateCompanyCommand, CompanyDto>> _logger = new();

    public IdempotencyBehaviorTests()
    {
        _currentUser.SetupGet(u => u.UserId).Returns(_userId);
        _tenantProvider.SetupGet(t => t.TenantId).Returns(_tenantId);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    [Fact]
    public async Task Handle_NonIdempotentRequest_CallsNextWithoutStore()
    {
        var behavior = new IdempotencyBehavior<GetCompanyQuery, CompanyDto>(
            _store.Object,
            _currentUser.Object,
            _tenantProvider.Object,
            _clock.Object,
            new RecordingLogger<IdempotencyBehavior<GetCompanyQuery, CompanyDto>>());
        var expected = new CompanyDto();

        var response = await behavior.Handle(new GetCompanyQuery(Guid.NewGuid()), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        _store.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_MissingKey_CallsNextWithoutStore(string? key)
    {
        var expected = new CompanyDto();

        var response = await CreateBehavior().Handle(Command(key), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        _store.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_AnonymousUser_CallsNextWithoutStore()
    {
        _currentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        var expected = new CompanyDto();

        var response = await CreateBehavior().Handle(Command("key"), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        _store.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_KeyTooLong_ThrowsValidationError()
    {
        var key = new string('k', IdempotencyDefaults.MaxKeyLength + 1);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => CreateBehavior().Handle(Command(key), _ => Task.FromResult(new CompanyDto()), CancellationToken.None));

        Assert.True(exception.Errors.ContainsKey("idempotency_key"));
        _store.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_NewKey_ExecutesAndStoresCompletedRecord()
    {
        IdempotencyRecord? begun = null;
        _store.Setup(s => s.FindAsync(_userId, "key-1", It.IsAny<CancellationToken>())).ReturnsAsync((IdempotencyRecord?)null);
        _store
            .Setup(s => s.TryBeginAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>()))
            .Callback<IdempotencyRecord, CancellationToken>((r, _) => begun = r)
            .ReturnsAsync(value: true);
        var expected = new CompanyDto { Code = "ACME", LegalName = "Acme" };
        var command = Command("  key-1 ");

        var response = await CreateBehavior().Handle(command, _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        Assert.NotNull(begun);
        Assert.Equal("key-1", begun.Key);
        Assert.Equal("SEND", begun.Method);
        Assert.Equal(CommandPath, begun.Path);
        Assert.Equal(Fingerprint(command), begun.RequestHash);
        Assert.Equal(_tenantId, begun.TenantId);
        Assert.Equal(_userId, begun.UserId);
        Assert.Equal(Now.Add(IdempotencyDefaults.Lifetime), begun.ExpiresAt);
        Assert.Equal(200, begun.ResponseStatus);
        Assert.Equal(JsonSerializer.Serialize(expected), begun.ResponseBody);
        _store.Verify(s => s.CompleteAsync(begun, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ExpiredRecord_IsRemovedAndRequestReExecuted()
    {
        var command = Command("key-1");
        var expired = new IdempotencyRecord(_userId, _tenantId, "key-1", "SEND", CommandPath, Fingerprint(command), Now.AddMinutes(-1));
        _store.Setup(s => s.FindAsync(_userId, "key-1", It.IsAny<CancellationToken>())).ReturnsAsync(expired);
        _store.Setup(s => s.TryBeginAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>())).ReturnsAsync(value: true);
        var calls = 0;

        await CreateBehavior().Handle(
            command,
            _ =>
            {
                calls++;
                return Task.FromResult(new CompanyDto());
            },
            CancellationToken.None);

        Assert.Equal(1, calls);
        _store.Verify(s => s.RemoveAsync(expired, It.IsAny<CancellationToken>()), Times.Once);
        _store.Verify(s => s.CompleteAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CompletedRecord_ReplaysStoredResponse()
    {
        var command = Command("key-1");
        var stored = new CompanyDto { Code = "STORED", LegalName = "Stored SA" };
        var existing = new IdempotencyRecord(_userId, _tenantId, "key-1", "SEND", CommandPath, Fingerprint(command), Now.AddHours(1));
        existing.Complete(200, new Dictionary<string, string>(StringComparer.Ordinal), JsonSerializer.Serialize(stored));
        _store.Setup(s => s.FindAsync(_userId, "key-1", It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        var nextCalled = false;

        var response = await CreateBehavior().Handle(
            command,
            _ =>
            {
                nextCalled = true;
                return Task.FromResult(new CompanyDto());
            },
            CancellationToken.None);

        Assert.False(nextCalled);
        Assert.Equal(stored, response);
        Assert.Equal(1003, Assert.Single(_logger.Entries).EventId);
        _store.Verify(s => s.TryBeginAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_KeyUsedForDifferentPayload_ThrowsBusinessRuleViolation()
    {
        var existing = new IdempotencyRecord(_userId, _tenantId, "key-1", "SEND", CommandPath, "other-hash", Now.AddHours(1));
        existing.Complete(200, new Dictionary<string, string>(StringComparer.Ordinal), "{}");
        _store.Setup(s => s.FindAsync(_userId, "key-1", It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var exception = await Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => CreateBehavior().Handle(Command("key-1"), _ => Task.FromResult(new CompanyDto()), CancellationToken.None));

        Assert.Equal("idempotency_key_reused", exception.Code);
    }

    [Fact]
    public async Task Handle_MatchingRecordStillInProgress_ThrowsConflict()
    {
        var command = Command("key-1");
        var existing = new IdempotencyRecord(_userId, _tenantId, "key-1", "SEND", CommandPath, Fingerprint(command), Now.AddHours(1));
        _store.Setup(s => s.FindAsync(_userId, "key-1", It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => CreateBehavior().Handle(command, _ => Task.FromResult(new CompanyDto()), CancellationToken.None));

        Assert.Equal("idempotency_in_progress", exception.Code);
    }

    [Fact]
    public async Task Handle_ConcurrentBegin_ThrowsConflict()
    {
        _store.Setup(s => s.FindAsync(_userId, "key-1", It.IsAny<CancellationToken>())).ReturnsAsync((IdempotencyRecord?)null);
        _store.Setup(s => s.TryBeginAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>())).ReturnsAsync(value: false);
        var nextCalled = false;

        var exception = await Assert.ThrowsAsync<ConflictException>(() => CreateBehavior().Handle(
            Command("key-1"),
            _ =>
            {
                nextCalled = true;
                return Task.FromResult(new CompanyDto());
            },
            CancellationToken.None));

        Assert.Equal("idempotency_in_progress", exception.Code);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task Handle_HandlerFails_RemovesRecordAndRethrows()
    {
        IdempotencyRecord? begun = null;
        _store.Setup(s => s.FindAsync(_userId, "key-1", It.IsAny<CancellationToken>())).ReturnsAsync((IdempotencyRecord?)null);
        _store
            .Setup(s => s.TryBeginAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>()))
            .Callback<IdempotencyRecord, CancellationToken>((r, _) => begun = r)
            .ReturnsAsync(value: true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateBehavior().Handle(Command("key-1"), _ => throw new InvalidOperationException("boom"), CancellationToken.None));

        Assert.NotNull(begun);
        _store.Verify(s => s.RemoveAsync(begun, CancellationToken.None), Times.Once);
        _store.Verify(s => s.CompleteAsync(It.IsAny<IdempotencyRecord>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task Handle_NullNext_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateBehavior().Handle(Command("key"), null!, CancellationToken.None));

    private static CreateCompanyCommand Command(string? key) =>
        new() { Code = "ACME", LegalName = "Acme SA", IdempotencyKey = key };

    private static string Fingerprint(CreateCompanyCommand command) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(command))));

    private IdempotencyBehavior<CreateCompanyCommand, CompanyDto> CreateBehavior() =>
        new(_store.Object, _currentUser.Object, _tenantProvider.Object, _clock.Object, _logger);
}
