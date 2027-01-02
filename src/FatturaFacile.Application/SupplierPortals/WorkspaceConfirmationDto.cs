// <copyright file="WorkspaceConfirmationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The latest confirmation of an order.</summary>
/// <param name="ConfirmationNumber">The number.</param>
/// <param name="ConfirmedAt">The day.</param>
/// <param name="HasVariance">Whether it differs from the order.</param>
public sealed record WorkspaceConfirmationDto(string ConfirmationNumber, DateOnly ConfirmedAt, bool HasVariance);
