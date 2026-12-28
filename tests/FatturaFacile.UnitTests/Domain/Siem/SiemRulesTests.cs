// <copyright file="SiemRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Domain.Siem;

/// <summary>The pure rules of the SIEM.</summary>
public sealed class SiemRulesTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);

    /// <summary>Every member of the SIEM DTOs is mapped.</summary>
    [Fact]
    public void Mappings_AreComplete()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<SiemMappingProfile>(), NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();
    }

    /// <summary>A sealed record matches its hash until its content changes.</summary>
    [Fact]
    public void Chain_DetectsAnEdit()
    {
        var log = new UserAccessLog { TenantId = Guid.NewGuid(), OccurredAt = Now.AddTicks(7), GeoLatitude = 46.5 };

        log.Seal(4, ChainedRecord.Genesis);

        Assert.Equal(5, log.ChainSequence);
        Assert.Equal(Now, log.OccurredAt);
        Assert.Equal(log.ImmutableHash, log.ComputeHash());
        log.IsSysadminAction = true;
        Assert.NotEqual(log.ImmutableHash, log.ComputeHash());

        var entry = new PersonalDataAccessLog { OccurredAt = Now };
        entry.Seal(0, ChainedRecord.Genesis);
        Assert.Equal(ChainedRecord.GlobalChain, entry.ChainKey);
    }

    /// <summary>Only a movement faster than the limit over a meaningful distance is impossible.</summary>
    [Fact]
    public void ImpossibleTravel_NeedsDistanceAndSpeed()
    {
        var distance = ImpossibleTravelDetector.DistanceKm((47.3769, 8.5417), (40.7128, -74.006));

        Assert.InRange(distance, 6200, 6400);
        Assert.NotNull(ImpossibleTravelDetector.ImpossibleSpeed(distance, TimeSpan.FromHours(1), 900, 50));
        Assert.Null(ImpossibleTravelDetector.ImpossibleSpeed(distance, TimeSpan.FromHours(10), 900, 50));
        Assert.Null(ImpossibleTravelDetector.ImpossibleSpeed(10, TimeSpan.FromSeconds(1), 900, 50));
    }

    /// <summary>Credentials and identifiers are removed from texts and contexts.</summary>
    [Fact]
    public void Telemetry_IsSanitized()
    {
        using var context = JsonDocument.Parse("""{"password":"x","items":["Bearer abcdefghij123",1],"note":"CH9300762011623852957"}""");
        var entry = new TelemetryEntry
        {
            Message = "password=hunter2 card 4111 1111 1111 1111 avs 756.1234.5678.97",
            TraceId = new string('0', 32),
            SpanId = "00f067aa0ba902b7",
            Context = context.RootElement,
            OccurredAt = Now.AddDays(1).ToString("O"),
        };

        var record = TechnicalErrorFactory.Create(entry, tenantId: null, Now);

        Assert.DoesNotContain("hunter2", record.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("4111", record.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("756.1234", record.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("abcdefghij", record.ContextJson, StringComparison.Ordinal);
        Assert.DoesNotContain("CH93", record.ContextJson, StringComparison.Ordinal);
        Assert.Contains(TelemetryRedactor.Mask, record.ContextJson, StringComparison.Ordinal);
        Assert.Null(record.TraceId);
        Assert.Equal("00f067aa0ba902b7", record.SpanId);
        Assert.Equal(Now, record.OccurredAt);
    }

    /// <summary>The platform comes from the header, then the user agent; e-mails are masked.</summary>
    /// <param name="declared">The header.</param>
    /// <param name="agent">The user agent.</param>
    /// <param name="expected">The platform.</param>
    [Theory]
    [InlineData("angular", null, "Web")]
    [InlineData("wpf", null, "WpfDesktop")]
    [InlineData("mobile", null, "FlutterMobile")]
    [InlineData("api", "Mozilla/5.0", "PublicApi")]
    [InlineData(null, "Mozilla/5.0", "Web")]
    [InlineData(null, "Dart/3.0", "FlutterMobile")]
    [InlineData(null, "FatturaFacile-Desktop", "WpfDesktop")]
    [InlineData(null, "curl", "PublicApi")]
    public void Client_IsRecognised(string? declared, string? agent, string expected)
    {
        var client = new Client(declared, agent);

        Assert.Equal(expected, SiemClient.Platform(client));
        Assert.Equal(64, SiemClient.Fingerprint(client).Length);
        Assert.Equal("j***@example.com", SiemClient.MaskEmail(" John@Example.com "));
        Assert.Null(SiemClient.MaskEmail(email: null));
    }

    private sealed class Client(string? declared, string? agent) : ISiemClientContext
    {
        public string? IpAddress => null;

        public string? UserAgent => agent;

        public string? TraceId => null;

        public string? Header(string name) => string.Equals(name, "X-Client-Platform", StringComparison.Ordinal) ? declared : null;
    }
}
