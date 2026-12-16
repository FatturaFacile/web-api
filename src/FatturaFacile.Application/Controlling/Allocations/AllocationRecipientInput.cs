// <copyright file="AllocationRecipientInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>A recipient as sent by the client.</summary>
/// <param name="Type">The type.</param>
/// <param name="Id">The recipient.</param>
/// <param name="Weight">The weight.</param>
public sealed record AllocationRecipientInput(string? Type, Guid? Id, decimal? Weight);
