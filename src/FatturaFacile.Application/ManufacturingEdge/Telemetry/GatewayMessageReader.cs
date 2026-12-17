// <copyright file="GatewayMessageReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>Turns raw OPC UA, MQTT (incl. Sparkplug B JSON) and Modbus messages into signals.</summary>
public static class GatewayMessageReader
{
    private const string SparkplugPrefix = "spBv1.0/";
    private static readonly string[] RegisterFunctions = ["holding", "input"];
    private static readonly string[] BitFunctions = ["coil", "discrete"];

    /// <summary>Extracts the signals of a message.</summary>
    /// <param name="protocol">The protocol.</param>
    /// <param name="source">The message.</param>
    /// <param name="receivedAt">The time used when the message carries none.</param>
    /// <returns>The signals.</returns>
    public static IReadOnlyList<RawSignal> Extract(string protocol, JsonObject source, DateTime receivedAt)
    {
        ArgumentNullException.ThrowIfNull(source);
        return protocol switch
        {
            EdgeVocabulary.OpcUa => OpcUa(source, receivedAt),
            EdgeVocabulary.Mqtt => Mqtt(source, receivedAt),
            _ => Modbus(source, receivedAt),
        };
    }

    /// <summary>Tells whether an incoming source matches the configured one.</summary>
    /// <param name="protocol">The protocol.</param>
    /// <param name="incoming">The incoming key.</param>
    /// <param name="configured">The configured key or MQTT filter.</param>
    /// <returns>True on a match.</returns>
    public static bool Matches(string protocol, string incoming, string configured)
    {
        ArgumentNullException.ThrowIfNull(incoming);
        ArgumentNullException.ThrowIfNull(configured);
        if (string.Equals(incoming, configured, StringComparison.Ordinal))
        {
            return true;
        }

        if (string.Equals(protocol, EdgeVocabulary.Modbus, StringComparison.Ordinal))
        {
            var parts = incoming.Split(':');
            return parts.Length == 3 && string.Equals(parts[1] + ":" + parts[2], configured, StringComparison.Ordinal);
        }

        return string.Equals(protocol, EdgeVocabulary.Mqtt, StringComparison.Ordinal) && MatchesTopic(incoming.Split('/'), configured.Split('/'));
    }

    private static bool MatchesTopic(string[] topic, string[] filter)
    {
        for (var index = 0; index < filter.Length; index++)
        {
            if (string.Equals(filter[index], "#", StringComparison.Ordinal))
            {
                return index == filter.Length - 1;
            }

            if (index >= topic.Length || (!string.Equals(filter[index], "+", StringComparison.Ordinal) && !string.Equals(filter[index], topic[index], StringComparison.Ordinal)))
            {
                return false;
            }
        }

        return filter.Length == topic.Length;
    }

    private static DateTime Time(JsonNode? value, DateTime fallback)
    {
        if (value is JsonValue number && number.GetValueKind() == JsonValueKind.Number && decimal.TryParse(number.ToJsonString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var epoch))
        {
            var seconds = epoch > 100_000_000_000m ? epoch / 1000m : epoch;
            return seconds is >= 0m and < 100_000_000_000m ? DateTime.UnixEpoch.AddSeconds((double)seconds) : fallback;
        }

        return EdgeBody.Instant(value) ?? fallback;
    }

    private static List<RawSignal> OpcUa(JsonObject source, DateTime receivedAt)
    {
        if (source["Messages"] is JsonArray dataSets)
        {
            List<RawSignal> signals = [];
            foreach (var item in dataSets)
            {
                if (item is not JsonObject dataSet || dataSet["Payload"] is not JsonObject payload)
                {
                    throw new InvalidGatewayMessageException("A DataSetMessage has no \"Payload\".");
                }

                var at = Time(dataSet["Timestamp"], receivedAt);
                signals.AddRange(payload.Select(pair => Node(pair.Key, pair.Value, at)));
            }

            return signals;
        }

        var nodeId = EdgeBody.Text(source["nodeId"]);
        if (string.IsNullOrWhiteSpace(nodeId))
        {
            throw new InvalidGatewayMessageException("The message has no \"nodeId\".");
        }

        var value = source["value"] ?? source["Value"] ?? throw new InvalidGatewayMessageException("The message has no \"value\".");
        var time = source["sourceTimestamp"] ?? source["SourceTimestamp"] ?? source["timestamp"];
        return [Node(nodeId, value, Time(time, receivedAt))];
    }

    private static RawSignal Node(string nodeId, JsonNode? value, DateTime at)
    {
        if (value is JsonObject wrapper && (wrapper.ContainsKey("Value") || wrapper.ContainsKey("Body")))
        {
            at = Time(wrapper["SourceTimestamp"], at);
            value = wrapper["Value"] ?? wrapper["Body"];
            if (value is JsonObject inner && inner.ContainsKey("Body"))
            {
                value = inner["Body"];
            }
        }

        return new RawSignal(nodeId, value?.DeepClone(), at);
    }

    private static List<RawSignal> Mqtt(JsonObject source, DateTime receivedAt)
    {
        var topic = EdgeBody.Text(source["topic"]);
        if (string.IsNullOrWhiteSpace(topic) || topic.Contains('+', StringComparison.Ordinal) || topic.Contains('#', StringComparison.Ordinal))
        {
            throw new InvalidGatewayMessageException("The message needs a \"topic\" without wildcards.");
        }

        if (!source.ContainsKey("payload"))
        {
            throw new InvalidGatewayMessageException("The message has no \"payload\".");
        }

        var payload = Payload(source["payload"]);
        var time = Time(source["timestamp"] ?? (payload as JsonObject)?["timestamp"], receivedAt);
        if (!topic.StartsWith(SparkplugPrefix, StringComparison.Ordinal) || payload is not JsonObject body || body["metrics"] is not JsonArray metrics)
        {
            return [new RawSignal(topic, payload, time)];
        }

        List<RawSignal> signals = [];
        foreach (var item in metrics)
        {
            if (item is not JsonObject metric || EdgeBody.Text(metric["name"]) is not { } name || !metric.ContainsKey("value"))
            {
                throw new InvalidGatewayMessageException("A Sparkplug metric needs a \"name\" and a \"value\".");
            }

            signals.Add(new RawSignal(topic.TrimEnd('/') + "/" + name, metric["value"]?.DeepClone(), Time(metric["timestamp"], time)));
        }

        return signals;
    }

    private static JsonNode? Payload(JsonNode? content)
    {
        if (EdgeBody.Text(content) is not { } text)
        {
            return content?.DeepClone();
        }

        var trimmed = text.Trim();
        if (trimmed is ['{' or '[', ..])
        {
            try
            {
                return JsonNode.Parse(trimmed);
            }
            catch (JsonException)
            {
                return JsonValue.Create(trimmed);
            }
        }

        return JsonValue.Create(trimmed);
    }

    private static List<RawSignal> Modbus(JsonObject source, DateTime receivedAt)
    {
        if (source["blocks"] is not JsonArray { Count: > 0 } blocks)
        {
            throw new InvalidGatewayMessageException("The message has no \"blocks\".");
        }

        var time = Time(source["timestamp"], receivedAt);
        var unit = Integer(source["unit_id"]);
        List<RawSignal> signals = [];
        foreach (var item in blocks)
        {
            var block = item as JsonObject ?? throw new InvalidGatewayMessageException("A block must be an object.");
            var function = EdgeBody.Text(block["function"]);
            var isRegister = RegisterFunctions.Contains(function, StringComparer.Ordinal);
            if (!isRegister && !BitFunctions.Contains(function, StringComparer.Ordinal))
            {
                throw new InvalidGatewayMessageException("A block needs a \"function\" of holding, input, coil or discrete.");
            }

            if (Integer(block["address"]) is not (>= 0 and <= 65535) || block[isRegister ? "registers" : "values"] is not JsonArray { Count: > 0 } values || values.Count > (isRegister ? 125 : 2000))
            {
                throw new InvalidGatewayMessageException("A block needs an \"address\" from 0 to 65535 and a bounded list of values.");
            }

            var address = Integer(block["address"])!.Value;
            for (var index = 0; index < values.Count; index++)
            {
                JsonArray words = isRegister
                    ? [.. values.Skip(index).Take(2).Select(word => JsonValue.Create(Integer(word) ?? -1))]
                    : [JsonValue.Create(Bit(values[index]))];
                var key = function + ":" + (address + index).ToString(CultureInfo.InvariantCulture);
                var prefix = unit is { } number ? number.ToString(CultureInfo.InvariantCulture) + ":" : string.Empty;
                signals.Add(new RawSignal(prefix + key, words, time));
            }
        }

        return signals;
    }

    private static int? Integer(JsonNode? node) =>
        node is JsonValue value && value.GetValueKind() == JsonValueKind.Number && int.TryParse(value.ToJsonString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static int Bit(JsonNode? node)
    {
        var isSet = node?.GetValueKind() == JsonValueKind.True || (Integer(node) ?? 0) != 0;
        return isSet ? 1 : 0;
    }
}
