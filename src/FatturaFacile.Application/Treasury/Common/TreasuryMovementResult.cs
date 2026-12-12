// <copyright file="TreasuryMovementResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// The outcome of a treasury posting: the movement and whether this request recorded it (201) or an earlier request with the same
/// client key did (200).
/// </summary>
/// <param name="Movement">The movement.</param>
/// <param name="Created">Whether this request recorded the movement.</param>
public sealed record TreasuryMovementResult(TreasuryMovementDto Movement, bool Created);
