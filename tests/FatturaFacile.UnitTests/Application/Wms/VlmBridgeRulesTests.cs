// <copyright file="VlmBridgeRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Application.Wms.VlmDevices;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// The rules of the vertical lift bridge: the signature of the callbacks, the callback payload, the secrets and the gateway overrides.
/// </summary>
public sealed class VlmBridgeRulesTests
{
    [Fact]
    public void Sign_WritesTheShaPrefixAndTheHexHmacOfTheBody()
    {
        var signature = VlmSignature.Sign(/*lang=json,strict*/ "{\"a\":1}", "secret");

        Assert.StartsWith("sha256=", signature, StringComparison.Ordinal);
        Assert.Equal(7 + 64, signature.Length);
        Assert.Equal(signature, VlmSignature.Sign(/*lang=json,strict*/ "{\"a\":1}", "secret"));
        Assert.NotEqual(signature, VlmSignature.Sign(/*lang=json,strict*/ "{\"a\":2}", "secret"));
        Assert.NotEqual(signature, VlmSignature.Sign(/*lang=json,strict*/ "{\"a\":1}", "other"));
    }

    [Theory]
    [InlineData(null, "sha256=00")]
    [InlineData("", "sha256=00")]
    [InlineData("secret", null)]
    [InlineData("secret", "")]
    [InlineData("secret", "sha256=00")]
    public void Verify_RefusesMissingOrWrongValues(string? secret, string? signature) =>
        Assert.False(VlmSignature.Verify("{}", signature, secret));

    [Fact]
    public void Verify_AcceptsTheSignatureOfTheBody() =>
        Assert.True(VlmSignature.Verify("{}", VlmSignature.Sign("{}", "secret"), "secret"));

    [Fact]
    public void Sign_RefusesNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => VlmSignature.Sign(null!, "secret"));
        Assert.Throws<ArgumentNullException>(() => VlmSignature.Sign("{}", null!));
    }

    [Fact]
    public void Vault_IssuesRandomSecrets_AndProtectsAndOpensValues()
    {
        var protector = new Mock<ISecretProtector>();
        protector.Setup(p => p.Protect("plain")).Returns("sealed");
        protector.Setup(p => p.Unprotect("sealed")).Returns("plain");
        var vault = new VlmSecretVault(protector.Object);

        var first = VlmSecretVault.NewSecret();

        Assert.Equal(48, first.Length);
        Assert.All(first, c => Assert.True(char.IsAsciiLetterOrDigit(c)));
        Assert.NotEqual(first, VlmSecretVault.NewSecret());
        Assert.Equal("sealed", vault.Seal("plain"));
        Assert.Equal("plain", vault.Open("sealed"));
        Assert.Null(vault.Open(null));
        Assert.Null(vault.Open(string.Empty));
    }

    [Fact]
    public void CallbackRoute_NamesThePublicPathOfTheLift()
    {
        var id = Guid.NewGuid();

        Assert.Equal($"/api/v1/wms/vlm/callbacks/{id}", VlmCallbackRoute.PathOf(id));
    }

    [Fact]
    public void Callback_ReadsTheRequiredAndOptionalFields()
    {
        var failures = new List<ValidationFailure>();

        var minimal = VlmCallbackPayload.Read(/*lang=json,strict*/ "{\"correlation_id\":\"abc\",\"status\":\"in_progress\"}", failures);
        var full = VlmCallbackPayload.Read(/*lang=json,strict*/ "{\"correlation_id\":\"abc\",\"status\":\"completed\",\"quantity\":2.5,\"error\":null}", failures);
        var failed = VlmCallbackPayload.Read(/*lang=json,strict*/ "{\"correlation_id\":\"abc\",\"status\":\"failed\",\"quantity\":null,\"error\":\"jam\"}", failures);

        Assert.Empty(failures);
        Assert.Equal(("abc", "in_progress", null, null), (minimal!.CorrelationId, minimal.Status, minimal.Quantity, minimal.Error));
        Assert.Equal((2.5m, null), (full!.Quantity, full.Error));
        Assert.Equal("jam", failed!.Error);
        Assert.Contains("correlation_id", full.RawJson, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("not json", "correlation_id")]
    [InlineData("[1]", "correlation_id")]
    [InlineData("{}", "correlation_id")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":5,\"status\":\"completed\"}", "correlation_id")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":\"\",\"status\":\"completed\"}", "correlation_id")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":\"0123456789012345678901234567890123456\",\"status\":\"completed\"}", "correlation_id")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":\"a\"}", "status")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":\"a\",\"status\":\"queued\"}", "status")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":\"a\",\"status\":\"completed completed completed\"}", "status")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":\"a\",\"status\":\"completed\",\"error\":5}", "error")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":\"a\",\"status\":\"completed\",\"quantity\":\"x\"}", "quantity")]
    [InlineData(/*lang=json,strict*/ "{\"correlation_id\":\"a\",\"status\":\"completed\",\"quantity\":-1}", "quantity")]
    public void Callback_ReportsEveryInvalidField(string body, string field)
    {
        var failures = new List<ValidationFailure>();

        var payload = VlmCallbackPayload.Read(body, failures);

        Assert.Null(payload);
        Assert.Contains(field, failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void Callback_RefusesAnOverlongError()
    {
        var failures = new List<ValidationFailure>();

        _ = VlmCallbackPayload.Read("{\"correlation_id\":\"a\",\"status\":\"failed\",\"error\":\"" + new string('e', 1001) + "\"}", failures);

        Assert.Equal(["error"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void Statuses_TellTheEndStates()
    {
        Assert.All(new[] { "completed", "failed", "cancelled" }, s => Assert.True(WmsVlmRequestStatuses.IsTerminal(s)));
        Assert.All(WmsVlmRequestStatuses.Open, s => Assert.False(WmsVlmRequestStatuses.IsTerminal(s)));
        Assert.Equal(6, WmsVlmRequestStatuses.All.Count);
        Assert.DoesNotContain("queued", WmsVlmRequestStatuses.Reportable);
        Assert.Equal(["modula", "kardex", "haenel"], WmsVlmVendors.All);
        Assert.Equal(["offline", "idle", "busy", "error"], WmsVlmDeviceStatuses.All);
        Assert.Equal(["pick", "put_away", "inventory"], WmsVlmRequestTypes.All);
    }

    [Fact]
    public void Request_AppliesAStatusOnce_AndKeepsEndStatesFinal()
    {
        var at = new DateTime(2026, 6, 15, 8, 0, 0, DateTimeKind.Utc);
        var request = NewRequest();
        request.Describe(new VlmRequestDetails { Quantity = 5m, PositionCode = "P1" });

        Assert.True(request.Apply("in_progress", null, null, "fallback", /*lang=json,strict*/ "{\"x\":1}", at));
        Assert.Null(request.CompletedAt);
        Assert.True(request.Apply("completed", null, null, "fallback", null, at));
        Assert.False(request.Apply("failed", 1m, "late", "fallback", null, at.AddHours(1)));

        Assert.Equal(("completed", 5m, null, /*lang=json,strict*/ "{\"x\":1}", (DateTime?)at), (request.Status, request.QuantityConfirmed, request.ErrorMessage, request.ResponseJson, request.CompletedAt));
    }

    [Fact]
    public void Request_Failure_KeepsTheReasonOrTheFallback_AndCanBeRequeuedOnlyWhenFailed()
    {
        var at = DateTime.UtcNow;
        var withReason = NewRequest();
        var withoutReason = NewRequest();
        var open = NewRequest();

        _ = withReason.Apply("failed", null, "jammed", "fallback", null, at);
        _ = withoutReason.Apply("failed", null, null, "fallback", null, at);
        withReason.Requeue();

        Assert.Equal(("queued", null, null), (withReason.Status, withReason.ErrorMessage, withReason.CompletedAt));
        Assert.Equal("fallback", withoutReason.ErrorMessage);
        Assert.Throws<InvalidOperationException>(open.Requeue);
    }

    [Fact]
    public void Request_Dispatch_StoresTheReference_TrimmedToTheColumn_AndCountsAttempts()
    {
        var request = NewRequest();

        request.CountAttempt();
        request.KeepResponse(/*lang=json,strict*/ "{\"refused\":true}");
        request.Dispatch(new string('r', 130), /*lang=json,strict*/ "{\"ok\":true}", DateTime.UtcNow);

        Assert.Equal((1, "dispatched", 120, /*lang=json,strict*/ "{\"ok\":true}"), (request.Attempts, request.Status, request.ExternalReference!.Length, request.ResponseJson));
    }

    [Fact]
    public void Device_ChangesItsTermsAndTheirSecrets_AndRefusesAnUnknownMaker()
    {
        var device = NewDevice();
        var other = Terms() with { Code = "VLM-2", Name = "Second", Vendor = WmsVlmVendors.Kardex, IsActive = false, SettingsJson = "{}" };

        device.Change(other);
        device.ReplaceAuthToken("sealed");
        device.RotateSecret("sealed-2");

        Assert.Equal(("VLM-2", "kardex", false, "sealed", "sealed-2"), (device.Code, device.Vendor, device.IsActive, device.AuthTokenProtected, device.CallbackSecretProtected));
        device.ReplaceAuthToken(null);
        Assert.Null(device.AuthTokenProtected);
        device.ReplaceAuthToken(string.Empty);
        Assert.Null(device.AuthTokenProtected);
        Assert.Throws<ArgumentOutOfRangeException>(() => device.Change(Terms() with { Vendor = "unknown" }));
        Assert.Throws<ArgumentNullException>(() => device.Change(null!));
        Assert.Throws<ArgumentException>(() => device.RotateSecret(string.Empty));
    }

    [Fact]
    public void Device_FollowsItsGateway()
    {
        var at = new DateTime(2026, 6, 15, 8, 0, 0, DateTimeKind.Utc);
        var device = NewDevice();

        device.RecordPing(alive: true, hasOpenRequests: true, error: null, at);
        var busy = device.Status;
        device.RecordPing(alive: true, hasOpenRequests: false, error: null, at);
        var idle = device.Status;
        device.RecordPing(alive: false, hasOpenRequests: false, "down", at.AddHours(1));
        var offline = (device.Status, device.LastError, device.LastSeenAt);
        device.MarkBusy(at.AddHours(2));
        device.MarkError("jam");
        var failed = (device.Status, device.LastError);
        device.Refresh(hasOpenRequests: true, failure: null);
        var refreshedBusy = device.Status;
        device.Refresh(hasOpenRequests: false, failure: "again");
        var refreshedFailed = (device.Status, device.LastError);
        device.Refresh(hasOpenRequests: false, failure: null);
        device.MarkSeen(at.AddHours(3));

        Assert.Equal(("busy", "idle"), (busy, idle));
        Assert.Equal(("offline", "down", (DateTime?)at), offline);
        Assert.Equal(("error", "jam"), failed);
        Assert.Equal("busy", refreshedBusy);
        Assert.Equal(("error", "again"), refreshedFailed);
        Assert.Equal(("idle", (DateTime?)at.AddHours(3)), (device.Status, device.LastSeenAt));
    }

    [Fact]
    public void Settings_AcceptTheGatewayOverrides()
    {
        var failures = new List<ValidationFailure>();

        VlmDeviceRules.CheckSettings(failures, Settings(/*lang=json,strict*/ "{\"dispatch_path\":\"/a\",\"operations\":{\"pick\":\"PICK\"},\"statuses\":{\"DONE\":\"completed\"}}"));
        VlmDeviceRules.CheckSettings(failures, Settings("[]"));
        VlmDeviceRules.CheckSettings(failures, Settings(/*lang=json,strict*/ "{\"operations\":[],\"statuses\":[]}"));
        VlmDeviceRules.CheckSettings(failures, default);
        VlmDeviceRules.CheckSettings(failures, new Optional<JsonElement?>(value: null));

        Assert.Empty(failures);
    }

    [Theory]
    [InlineData("\"text\"", "settings")]
    [InlineData(/*lang=json,strict*/ "{\"dispatch_path\":5}", "settings.dispatch_path")]
    [InlineData(/*lang=json,strict*/ "{\"ping_path\":\"%PATH%\"}", "settings.ping_path")]
    [InlineData(/*lang=json,strict*/ "{\"operations\":\"x\"}", "settings.operations")]
    [InlineData(/*lang=json,strict*/ "{\"operations\":{\"pick\":5}}", "settings.operations.pick")]
    [InlineData(/*lang=json,strict*/ "{\"operations\":{\"pick\":\"%OPERATION%\"}}", "settings.operations.pick")]
    [InlineData(/*lang=json,strict*/ "{\"statuses\":[1]}", "settings.statuses")]
    [InlineData(/*lang=json,strict*/ "{\"statuses\":{\"DONE\":\"queued\"}}", "settings.statuses.DONE")]
    public void Settings_RefuseWrongValues(string json, string field)
    {
        var failures = new List<ValidationFailure>();
        var text = json.Replace("%PATH%", new string('p', 201), StringComparison.Ordinal).Replace("%OPERATION%", new string('o', 41), StringComparison.Ordinal);

        VlmDeviceRules.CheckSettings(failures, Settings(text));

        Assert.Contains(field, failures.Select(f => f.PropertyName));
    }

    private static Optional<JsonElement?> Settings(string json)
    {
        using var document = JsonDocument.Parse(json);
        return new Optional<JsonElement?>(document.RootElement.Clone());
    }

    private static VlmDeviceTerms Terms() => new() { Code = "VLM-1", Name = "Lift", Vendor = WmsVlmVendors.Modula };

    private static VlmDevice NewDevice() => new(Guid.NewGuid(), Terms(), "sealed-secret");

    private static VlmRequest NewRequest() => new(Guid.NewGuid(), Guid.NewGuid().ToString("D"), WmsVlmRequestTypes.Pick, "T1", 1);
}
