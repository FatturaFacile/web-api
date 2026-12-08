// <copyright file="SwissEbillParticipantTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Participants;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissEbill;

public sealed class SwissEbillParticipantTests
{
    private static readonly ParticipantRecord Record = new("41000000000000004", EbillParticipantStatuses.Enrolled, EbillChannelTypes.B2cPrivate, "Jane", Uid: null, "a@b.ch");

    [Theory]
    [InlineData("uid", "che116281710 tva", "CHE-116.281.710")]
    [InlineData("participant_id", " 123 ", "123")]
    [InlineData("iban", "ch93 0076 2011", "CH9300762011")]
    [InlineData("email", " A@B.CH ", "a@b.ch")]
    public void Criteria_AreCanonical(string type, string value, string expected)
    {
        var criteria = ParticipantLookupCriteria.Create(type, value)!;

        Assert.Equal((type, expected), (criteria.Type, criteria.Value));
        Assert.Equal(64, criteria.CacheKey().Length);
    }

    [Theory]
    [InlineData("uid", "CHE-1")]
    [InlineData("name", "x")]
    public void Criteria_RefuseWhatCannotBeAsked(string type, string value) => Assert.Null(ParticipantLookupCriteria.Create(type, value));

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    public async Task Lookup_NeedsAnEnabledIssuer(bool? enabled)
    {
        var harness = new SwissEbillHarness();
        if (enabled is { } value)
        {
            _ = harness.AddSetting(enabled: value);
        }

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => LookupAsync(harness));

        Assert.Equal(EbillErrors.EbillDisabled, error.Code);
    }

    [Fact]
    public async Task Lookup_CachesTheAnswerUntilItExpiresOrIsForced()
    {
        var harness = new SwissEbillHarness();
        _ = harness.AddSetting(enabled: true);
        Answers(harness, Record);

        var first = await LookupAsync(harness);
        var cached = await LookupAsync(harness);
        Calls(harness, 1);
        var forced = await LookupAsync(harness, force: true);
        harness.Now = harness.Now.AddHours(25);
        var expired = await LookupAsync(harness);

        Calls(harness, 3);
        Assert.All(new[] { first, cached, forced, expired }, r => Assert.Equal(Record, r));
        var entry = Assert.Single(harness.Lookups.Items);
        Assert.Equal(harness.Now.AddHours(24), entry.ExpiresAt);
    }

    [Fact]
    public async Task Lookup_CachesAMissForAtLeastOneHour()
    {
        var harness = new SwissEbillHarness();
        harness.Options.LookupCacheHours = 0;
        _ = harness.AddSetting(enabled: true);
        Answers(harness, record: null);

        var first = await LookupAsync(harness);
        var cached = await LookupAsync(harness);

        Assert.Null(first);
        Assert.Null(cached);
        Calls(harness, 1);
        Assert.Equal(harness.Now.AddHours(1), Assert.Single(harness.Lookups.Items).ExpiresAt);
    }

    [Theory]
    [InlineData(null, true, "gateway_unavailable")]
    [InlineData(429, false, "gateway_unavailable")]
    [InlineData(500, false, "gateway_unavailable")]
    [InlineData(403, false, "gateway_error")]
    [InlineData(null, false, "gateway_error")]
    public async Task Query_ReportsAGatewayFailureAsUpstream(int? status, bool network, string code)
    {
        var harness = new SwissEbillHarness();
        _ = harness.AddSetting(enabled: true);
        _ = harness.Gateway.Setup(g => g.LookupParticipantAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<ParticipantLookupCriteria>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EbillGatewayException("failed", status, "remote", network));

        var error = await Assert.ThrowsAsync<UpstreamFailureException>(() => QueryAsync(harness, "email", "a@b.ch"));

        Assert.Equal(code, error.Code);
        Assert.Empty(harness.Lookups.Items);
    }

    [Fact]
    public async Task Query_ReturnsTheParticipant()
    {
        var harness = new SwissEbillHarness();
        _ = harness.AddSetting(enabled: true);
        Answers(harness, Record);

        Assert.Equal(Record, await QueryAsync(harness, "email", "a@b.ch"));
    }

    [Fact]
    public async Task Query_RefusesAnIdentifierThatCannotBeAsked() =>
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => QueryAsync(new SwissEbillHarness(), "uid", "x"));

    [Fact]
    public void GatewayException_KeepsItsCauseAndMessage()
    {
        var cause = new InvalidOperationException("cause");

        Assert.Same(cause, new EbillGatewayException("message", cause).InnerException);
        Assert.Equal("message", new EbillGatewayException("message").Message);
        Assert.False(new EbillGatewayException().IsTransient);
    }

    private static void Answers(SwissEbillHarness harness, ParticipantRecord? record) =>
        _ = harness.Gateway.Setup(g => g.LookupParticipantAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<ParticipantLookupCriteria>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(record);

    private static void Calls(SwissEbillHarness harness, int times) =>
        harness.Gateway.Verify(g => g.LookupParticipantAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<ParticipantLookupCriteria>(), It.IsAny<CancellationToken>()), Times.Exactly(times));

    private static Task<ParticipantRecord?> LookupAsync(SwissEbillHarness harness, bool force = false) =>
        harness.Directory.LookupAsync(ParticipantLookupCriteria.Create("email", "a@b.ch")!, force, default);

    private static Task<ParticipantRecord?> QueryAsync(SwissEbillHarness harness, string type, string value) =>
        new LookupEbillParticipantQueryHandler(harness.Directory).Handle(new LookupEbillParticipantQuery { LookupType = type, LookupValue = value }, default);
}
