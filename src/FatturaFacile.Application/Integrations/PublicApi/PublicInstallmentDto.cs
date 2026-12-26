// <copyright file="PublicInstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>A due instalment.</summary>
/// <param name="Sequence">The order.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Amount">The amount.</param>
public sealed record PublicInstallmentDto(int Sequence, DateOnly DueDate, [property: FixedScaleDecimal(2)] decimal Amount);
