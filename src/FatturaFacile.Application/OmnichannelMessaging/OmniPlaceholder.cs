// <copyright file="OmniPlaceholder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Maps a placeholder number to the value that fills it.</summary>
/// <param name="Index">The number in the body.</param>
/// <param name="Key">The name.</param>
/// <param name="Label">The label shown to users.</param>
/// <param name="Source">The record value that fills it.</param>
public sealed record OmniPlaceholder(int Index, string? Key, string? Label, string? Source);
