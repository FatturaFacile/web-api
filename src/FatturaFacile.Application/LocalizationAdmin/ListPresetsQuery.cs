// <copyright file="ListPresetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The terminology presets with their state.</summary>
public sealed record ListPresetsQuery : IRequest<IReadOnlyList<PresetDto>>;
