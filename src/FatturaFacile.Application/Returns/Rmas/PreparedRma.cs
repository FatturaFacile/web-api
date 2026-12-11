// <copyright file="PreparedRma.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// A return authorisation checked against its source document.
/// </summary>
/// <param name="RequestedOn">The day of the request.</param>
/// <param name="WindowOverridden">Whether the request is accepted after the return window.</param>
/// <param name="Lines">The priced lines.</param>
public sealed record PreparedRma(DateOnly RequestedOn, bool WindowOverridden, IReadOnlyList<PreparedRmaLine> Lines);
