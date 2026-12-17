// <copyright file="MesWireResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>The result of one relayed message.</summary>
/// <param name="Id">The message.</param>
/// <param name="Status">The status.</param>
/// <param name="Message">The reason of a refusal.</param>
public sealed record MesWireResultDto(string? Id, string Status, string? Message);
