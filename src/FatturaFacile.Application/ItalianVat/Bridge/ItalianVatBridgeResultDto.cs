// <copyright file="ItalianVatBridgeResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Bridge;

/// <summary>
/// The outcome of a bridge run.
/// </summary>
/// <param name="Recorded">The lines recorded.</param>
/// <param name="Existing">The groups already recorded.</param>
/// <param name="Skipped">The groups that could not be recorded.</param>
public sealed record ItalianVatBridgeResultDto(int Recorded, int Existing, IReadOnlyList<ItalianVatBridgeSkipDto> Skipped);
