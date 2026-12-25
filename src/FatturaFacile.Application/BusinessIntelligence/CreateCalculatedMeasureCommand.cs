// <copyright file="CreateCalculatedMeasureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Creates a calculated measure.</summary>
/// <param name="Dataset">The dataset key.</param>
/// <param name="Key">The measure key.</param>
/// <param name="Label">The name.</param>
/// <param name="Formula">The formula over the base measures.</param>
/// <param name="Unit">The unit.</param>
/// <param name="Scale">The number of decimals.</param>
public sealed record CreateCalculatedMeasureCommand(string? Dataset, string? Key, string? Label, string? Formula, string? Unit, int? Scale)
    : ICommand<CalculatedMeasureDto>, ITransactionalRequest;
