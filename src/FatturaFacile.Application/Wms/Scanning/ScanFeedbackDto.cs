// <copyright file="ScanFeedbackDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The feedback a terminal plays.
/// </summary>
/// <param name="FeedbackSignal">success, warning or error.</param>
/// <param name="HapticPattern">The vibration in milliseconds.</param>
/// <param name="AudioCue">The sound.</param>
/// <param name="ErrorCode">The code of a warning or refusal.</param>
/// <param name="Code">The feedback code.</param>
/// <param name="Message">The translated text.</param>
/// <param name="NextExpectedScan">What to scan next.</param>
/// <param name="Details">Details.</param>
public sealed record ScanFeedbackDto(
    string FeedbackSignal,
    IReadOnlyList<int> HapticPattern,
    string AudioCue,
    string? ErrorCode,
    string Code,
    string Message,
    string? NextExpectedScan,
    IReadOnlyDictionary<string, object?> Details);
