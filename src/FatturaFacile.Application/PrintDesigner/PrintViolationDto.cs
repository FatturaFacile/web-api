// <copyright file="PrintViolationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A rule a layout breaks, as the API shows it.</summary>
public sealed class PrintViolationDto
{
    /// <summary>Gets the stable code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the severity: error or warning.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the key of the message in the dictionary of the client.</summary>
    public string MessageKey { get; init; } = string.Empty;

    /// <summary>Gets the values of the message.</summary>
    public IReadOnlyDictionary<string, object?> Params { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets the element the violation is about.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ElementId { get; init; }

    /// <summary>Gets the protected zone the violation is about.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Zone { get; init; }

    /// <summary>Gets the left edge of the offending box in millimetres.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>Gets the top of the offending box in millimetres.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }

    /// <summary>Gets the width of the offending box in millimetres.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>Gets the height of the offending box in millimetres.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Gets the bottom edge of the offending box in millimetres.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Bottom { get; init; }

    /// <summary>Gets the limit the box crosses in millimetres.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Limit { get; init; }

    /// <summary>Gets the message in the language of the request.</summary>
    public string Message { get; init; } = string.Empty;
}
