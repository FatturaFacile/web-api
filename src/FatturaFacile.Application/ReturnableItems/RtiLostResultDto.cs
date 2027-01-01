// <copyright file="RtiLostResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The buyout movements of a loss and the billings prepared for them.</summary>
/// <param name="Movements">The movements.</param>
/// <param name="Billings">The billings.</param>
public sealed record RtiLostResultDto(IReadOnlyList<RtiMovementDto> Movements, IReadOnlyList<RtiBillingDto> Billings);
