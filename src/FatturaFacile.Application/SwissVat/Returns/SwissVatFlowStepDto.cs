// <copyright file="SwissVatFlowStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// One step of the declaration flow.
/// </summary>
/// <param name="Step">The step: prepare, validate, finalize or export.</param>
/// <param name="Status">Completed, current or pending.</param>
/// <param name="Completed">Whether the step is done.</param>
public sealed record SwissVatFlowStepDto(string Step, string Status, bool Completed);
