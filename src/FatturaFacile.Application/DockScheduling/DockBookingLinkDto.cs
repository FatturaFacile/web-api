// <copyright file="DockBookingLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A carrier booking link.</summary>
/// <param name="Token">The token.</param>
/// <param name="Path">The path.</param>
/// <param name="ExpiresAt">The expires at.</param>
public sealed record DockBookingLinkDto(
    string Token, string Path, DateTime ExpiresAt);
