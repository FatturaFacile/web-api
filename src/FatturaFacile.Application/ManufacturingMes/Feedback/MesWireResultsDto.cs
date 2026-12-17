// <copyright file="MesWireResultsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>The results of a batch of relayed messages.</summary>
/// <param name="Results">The results in the order of the messages.</param>
public sealed record MesWireResultsDto(IReadOnlyList<MesWireResultDto> Results);
