// <copyright file="CountDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Who decides a level of a count and what they said.
/// </summary>
/// <param name="UserId">The approver.</param>
/// <param name="Text">The notes of an approval, or the reason of a rejection.</param>
public sealed record CountDecision(Guid? UserId, string? Text);
