// <copyright file="PresetApplicationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The active application of a preset.</summary>
/// <param name="Id">The application.</param>
/// <param name="AppliedAt">When.</param>
/// <param name="OverwriteManualOverrides">Whether manual texts were overwritten.</param>
/// <param name="AppliedKeys">The number of texts applied.</param>
/// <param name="SkippedKeys">The number of texts skipped.</param>
/// <param name="Outdated">Whether the preset changed since.</param>
public sealed record PresetApplicationDto(Guid Id, DateTime AppliedAt, bool OverwriteManualOverrides, int AppliedKeys, int SkippedKeys, bool Outdated);
