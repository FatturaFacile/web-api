// <copyright file="PreviewPresetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The differences applying a preset would make.</summary>
/// <param name="Code">The preset.</param>
/// <param name="Locale">Only one locale.</param>
public sealed record PreviewPresetQuery(string Code, string? Locale) : IRequest<IReadOnlyList<PresetPreviewRowDto>>;
