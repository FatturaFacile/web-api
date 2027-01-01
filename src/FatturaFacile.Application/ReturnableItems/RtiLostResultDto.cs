// <copyright file="RtiLostResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The buyout movements of a loss and the billings prepared for them.</summary>
public sealed record RtiLostResultDto(IReadOnlyList<RtiMovementDto> Movements, IReadOnlyList<RtiBillingDto> Billings);
