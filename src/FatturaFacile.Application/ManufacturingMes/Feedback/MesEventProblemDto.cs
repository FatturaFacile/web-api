// <copyright file="MesEventProblemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>Why an event was refused.</summary>
/// <param name="Status">The HTTP-like status.</param>
/// <param name="Code">The stable code.</param>
/// <param name="Detail">The explanation.</param>
public sealed record MesEventProblemDto(int Status, string Code, string Detail);
