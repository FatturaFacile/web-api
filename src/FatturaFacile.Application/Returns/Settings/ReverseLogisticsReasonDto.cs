// <copyright file="ReverseLogisticsReasonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// A reason code with its translated label.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Label">The label in the language of the request, or the stored label.</param>
/// <param name="IsDefect">Whether the reason is a defect of the goods.</param>
public sealed record ReverseLogisticsReasonDto(string Code, string Label, bool IsDefect);
