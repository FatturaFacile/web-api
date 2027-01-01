// <copyright file="TransferFailureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The transfer failure dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="Reason">The reason.</param>
public sealed record TransferFailureDto(Guid Id, string Reason);
