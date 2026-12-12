// <copyright file="CheckedRma.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// The result of the eligibility rules over a return request.
/// </summary>
/// <param name="WindowOverridden">Whether an approver accepted the return after its window.</param>
/// <param name="Lines">The checked lines.</param>
public sealed record CheckedRma(bool WindowOverridden, IReadOnlyList<CheckedRmaLine> Lines);
