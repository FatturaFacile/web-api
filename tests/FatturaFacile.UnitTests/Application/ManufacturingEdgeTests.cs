// <copyright file="ManufacturingEdgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.ManufacturingEdge;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using FatturaFacile.Application.ManufacturingMes.Feedback;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The protocol readers, the signal conversion and the MES event translation.</summary>
public sealed class ManufacturingEdgeTests
{
    private static readonly DateTime Received = new(2026, 1, 5, 8, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData("mqtt", "plant/a/state", "plant/+/state", true)]
    [InlineData("mqtt", "plant/a/b", "plant/#", true)]
    [InlineData("mqtt", "plant/a", "plant/a/b", false)]
    [InlineData("modbus", "1:holding:10", "holding:10", true)]
    [InlineData("opcua", "ns=2;s=a", "ns=2;s=b", false)]
    public void Matches_FollowsTheProtocol(string protocol, string incoming, string configured, bool expected) =>
        Assert.Equal(expected, GatewayMessageReader.Matches(protocol, incoming, configured));

    [Theory]
    [InlineData("opcua", /*lang=json,strict*/ """{"nodeId":"n","value":{"Value":{"Body":5},"SourceTimestamp":"2026-01-05T07:00:00Z"}}""", "n")]
    [InlineData("opcua", /*lang=json,strict*/ """{"Messages":[{"Timestamp":"2026-01-05T07:00:00Z","Payload":{"n":5}}]}""", "n")]
    [InlineData("mqtt", /*lang=json,strict*/ """{"topic":"spBv1.0/g/DDATA/e","payload":"{\"metrics\":[{\"name\":\"n\",\"value\":5}]}"}""", "spBv1.0/g/DDATA/e/n")]
    [InlineData("modbus", /*lang=json,strict*/ """{"blocks":[{"function":"coil","address":3,"values":[true]}]}""", "coil:3")]
    public void Extract_ReadsEachShape(string protocol, string message, string key)
    {
        var signal = Assert.Single(GatewayMessageReader.Extract(protocol, Parse(message), Received));

        Assert.Equal(key, signal.SourceKey);
    }

    [Theory]
    [InlineData("opcua", /*lang=json,strict*/ """{"value":1}""")]
    [InlineData("opcua", /*lang=json,strict*/ """{"nodeId":"n"}""")]
    [InlineData("opcua", /*lang=json,strict*/ """{"Messages":[{}]}""")]
    [InlineData("mqtt", /*lang=json,strict*/ """{"topic":"a/#","payload":1}""")]
    [InlineData("mqtt", /*lang=json,strict*/ """{"topic":"a"}""")]
    [InlineData("modbus", "{}")]
    [InlineData("modbus", /*lang=json,strict*/ """{"blocks":[{"function":"x","address":1,"values":[1]}]}""")]
    [InlineData("modbus", /*lang=json,strict*/ """{"blocks":[{"function":"holding","address":-1,"registers":[1]}]}""")]
    public void Extract_RefusesBrokenMessages(string protocol, string message) =>
        Assert.Throws<InvalidGatewayMessageException>(() => GatewayMessageReader.Extract(protocol, Parse(message), Received));

    [Theory]
    [InlineData("int16", "big", 65535, 0, "-1")]
    [InlineData("uint32", "little", 2, 1, "65538")]
    [InlineData("int32", "big", 65535, 65535, "-1")]
    [InlineData("float32", "big", 16256, 0, "1")]
    [InlineData("bool", "big", 7, 0, "1")]
    public void Value_DecodesRegisters(string type, string order, int first, int second, string expected)
    {
        var map = new ManufacturingMachineSignalMap { Protocol = EdgeVocabulary.Modbus, DataType = type, WordOrder = order };
        var signal = new RawSignal("holding:1", new JsonArray(first, second), Received);

        var value = SignalDecoder.Value(map, SignalDecoder.Select(signal, map));

        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), value);
    }

    [Theory]
    [InlineData("1", "RUNNING")]
    [InlineData("true", "FAULT")]
    [InlineData("\"idle\"", "IDLE")]
    [InlineData("\"unknown\"", null)]
    [InlineData("null", null)]
    public void State_UsesTheMapOrTheName(string raw, string? expected)
    {
        var map = new ManufacturingMachineSignalMap { Protocol = EdgeVocabulary.Mqtt, StateMap = /*lang=json,strict*/ """{"1":"RUNNING","true":"FAULT"}""" };

        Assert.Equal(expected, SignalDecoder.State(map, JsonNode.Parse(raw)));
    }

    [Theory]
    [InlineData("OeeShiftClosed", /*lang=json,strict*/ """{"machine_id":"m","shift_ref":"s","end":"2026-01-05T08:00:00Z","oee":{"total_count":5,"good_count":4}}""", "Shift")]
    [InlineData("OeeOrderCompleted", /*lang=json,strict*/ """{"run_id":"r","total":5,"scrap":1}""", "Order")]
    [InlineData("OeeSnapshotRevised", /*lang=json,strict*/ """{"window_start":"2026-01-05T07:00:00Z","window_end":"2026-01-05T08:00:00Z"}""", "Shift")]
    [InlineData("OeeSnapshotRevised", /*lang=json,strict*/ """{"work_order_ref":"0193e1a0-0000-7000-8000-000000000001","run_id":"r","total":5,"scrap_total":1}""", "Order")]
    [InlineData("ProductionCountCheckpoint", /*lang=json,strict*/ """{"good":4,"total":5}""", null)]
    [InlineData("MachineAlarmRaised", "{}", null)]
    public void Translate_MapsTheOutboxMessages(string type, string payload, string? scope)
    {
        var wire = new JsonObject { ["id"] = "i", ["type"] = type, ["occurred_at"] = "2026-01-05T08:00:00Z", ["payload"] = Parse(payload) };

        var translated = MesWireEventTranslator.Translate(wire, Guid.NewGuid());

        Assert.Equal(scope, translated!["scope"]?.GetValue<string>());
    }

    [Theory]
    [InlineData("event_type", "\"Unknown\"", "mes.event.invalid")]
    [InlineData("schema_version", "2", "mes.event.unsupported_schema")]
    [InlineData("tenant_id", "\"0193e1a0-0000-7000-8000-000000000002\"", "mes.tenant.forbidden")]
    [InlineData("metrics", "null", "mes.event.invalid")]
    public void Read_RefusesInvalidEvents(string field, string value, string code)
    {
        var tenant = Guid.NewGuid();
        var item = Checkpoint(tenant);
        item[field] = JsonNode.Parse(value);

        var (parsed, problem) = MesFeedbackEvent.Read(item, tenant);

        Assert.Null(parsed);
        Assert.Equal(code, problem!.Code);
    }

    [Fact]
    public void Read_KeepsTheCountsOfACheckpoint()
    {
        var tenant = Guid.NewGuid();

        var (parsed, problem) = MesFeedbackEvent.Read(Checkpoint(tenant), tenant);

        Assert.Null(problem);
        Assert.Equal(MesFeedbackEvent.CountScope, parsed!.Snapshot!.Scope);
    }

    private static JsonObject Parse(string json) => (JsonObject)JsonNode.Parse(json)!;

    private static JsonObject Checkpoint(Guid tenant) => new()
    {
        ["event_id"] = Guid.NewGuid().ToString(),
        ["idempotency_key"] = "k",
        ["event_type"] = "ProductionCountCheckpoint",
        ["schema_version"] = 1,
        ["tenant_id"] = tenant.ToString(),
        ["machine_id"] = Guid.NewGuid().ToString(),
        ["production_order_operation_id"] = Guid.NewGuid().ToString(),
        ["as_of_event_time"] = "2026-01-05T08:00:00Z",
        ["occurred_at"] = "2026-01-05T08:00:00Z",
        ["metrics"] = new JsonObject { ["good_count"] = 1 },
    };
}
