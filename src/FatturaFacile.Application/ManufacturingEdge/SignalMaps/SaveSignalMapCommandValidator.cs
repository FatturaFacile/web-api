// <copyright file="SaveSignalMapCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>Validates a signal mapping.</summary>
public sealed partial class SaveSignalMapCommandValidator : AbstractValidator<SaveSignalMapCommand>
{
    private const decimal Limit = 1_000_000_000m;

    /// <summary>Initializes a new instance of the <see cref="SaveSignalMapCommandValidator"/> class.</summary>
    /// <param name="machines">The machines.</param>
    /// <param name="gateways">The gateways.</param>
    /// <param name="maps">The mappings.</param>
    public SaveSignalMapCommandValidator(
        IRepository<ManufacturingMachine> machines,
        IRepository<ManufacturingEdgeGateway> gateways,
        IRepository<ManufacturingMachineSignalMap> maps)
    {
        _ = RuleFor(c => c.Body.MachineId)
            .NotNull()
            .MustAsync((id, token) => machines.AnyAsync(m => m.Id == id, token))
            .OverridePropertyName("machine_id");
        _ = RuleFor(c => c.Body.GatewayId)
            .MustAsync((id, token) => gateways.AnyAsync(g => g.Id == id, token))
            .When(c => c.Body.GatewayId is not null)
            .OverridePropertyName("gateway_id");
        _ = RuleFor(c => c.Body.Protocol).Must(p => EdgeVocabulary.Protocols.Contains(p, StringComparer.Ordinal)).OverridePropertyName("protocol");
        _ = RuleFor(c => c.Body.Signal).Must(s => EdgeVocabulary.Signals.Contains(s, StringComparer.Ordinal)).OverridePropertyName("signal");
        _ = RuleFor(c => c.Body.SourceKey)
            .NotEmpty()
            .MaximumLength(255)
            .Must((command, key) => IsSourceKey(command.Body.Protocol, key))
            .OverridePropertyName("source_key");
        _ = RuleFor(c => c.Body.DataType)
            .Must(t => EdgeVocabulary.DataTypes.Contains(t, StringComparer.Ordinal))
            .When(c => c.Body.DataType is not null || IsModbusNumber(c.Body))
            .OverridePropertyName("data_type");
        _ = RuleFor(c => c.Body.WordOrder).Must(o => o is null || EdgeVocabulary.WordOrders.Contains(o, StringComparer.Ordinal)).OverridePropertyName("word_order");
        _ = RuleFor(c => c.Body.ScaleFactor).InclusiveBetween(-Limit, Limit).OverridePropertyName("scale_factor");
        _ = RuleFor(c => c.Body.OffsetValue).InclusiveBetween(-Limit, Limit).OverridePropertyName("offset_value");
        _ = RuleFor(c => c.Body.ValuePath)
            .MaximumLength(255)
            .Must(p => p is null || ValuePathPattern.IsMatch(p))
            .OverridePropertyName("value_path");
        _ = RuleFor(c => c.Body.StateMap)
            .Must((command, map) => IsStateMap(command.Body.Signal, map))
            .OverridePropertyName("state_map");
        _ = RuleFor(c => c.Body.Unit).MaximumLength(12).OverridePropertyName("unit");
        _ = RuleFor(c => c)
            .MustAsync(async (command, token) =>
            {
                var body = command.Body;
                var sameSource = await maps.ListAsync(
                    m => m.MachineId == body.MachineId && m.Protocol == body.Protocol && m.SourceKey == body.SourceKey,
                    token).ConfigureAwait(false);
                return !sameSource.Any(m => m.Id != command.Id && string.Equals(m.Signal, body.Signal, StringComparison.Ordinal));
            })
            .OverridePropertyName("source_key");
    }

    [GeneratedRegex(@"^(\d{1,3}:)?(holding|input|coil|discrete):\d{1,5}$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex ModbusKeyPattern { get; }

    [GeneratedRegex(@"^[A-Za-z0-9_-]+(\.[A-Za-z0-9_-]+)*$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex ValuePathPattern { get; }

    private static bool IsStateMap(string? signal, IReadOnlyDictionary<string, string>? map) =>
        map is null || map.Count == 0 || IsValidStateMap(signal, map);

    private static bool IsValidStateMap(string? signal, IReadOnlyDictionary<string, string> map)
    {
        var isState = string.Equals(signal, ManufacturingMachineSignalMap.StateSignal, StringComparison.Ordinal);
        return isState && map.Count <= 50 && map.Values.All(v => EdgeVocabulary.States.Contains(v, StringComparer.Ordinal));
    }

    private static bool IsPlainLevel(string level) =>
        level.Length > 0 && !level.Contains('#', StringComparison.Ordinal) && !level.Contains('+', StringComparison.Ordinal);

    private static bool IsModbusNumber(SignalMapBody body) =>
        string.Equals(body.Protocol, EdgeVocabulary.Modbus, StringComparison.Ordinal) && EdgeVocabulary.NumericSignals.Contains(body.Signal, StringComparer.Ordinal);

    private static bool IsSourceKey(string? protocol, string? key) =>
        string.IsNullOrEmpty(key) || protocol switch
        {
            EdgeVocabulary.Modbus => ModbusKeyPattern.IsMatch(key),
            EdgeVocabulary.Mqtt => IsTopicFilter(key),
            _ => true,
        };

    private static bool IsTopicFilter(string filter)
    {
        var levels = filter.Split('/');
        return levels.Select((level, index) => IsTopicLevel(level, index == levels.Length - 1)).All(valid => valid);
    }

    private static bool IsTopicLevel(string level, bool last) =>
        string.Equals(level, "#", StringComparison.Ordinal) ? last : string.Equals(level, "+", StringComparison.Ordinal) || IsPlainLevel(level);
}
