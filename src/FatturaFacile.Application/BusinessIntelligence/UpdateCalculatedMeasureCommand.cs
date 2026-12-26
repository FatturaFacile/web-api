// <copyright file="UpdateCalculatedMeasureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Changes a calculated measure. Its dataset and key stay as they are.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Label">The name.</param>
/// <param name="Formula">The formula.</param>
/// <param name="Unit">The unit.</param>
/// <param name="Scale">The number of decimals.</param>
public sealed record UpdateCalculatedMeasureCommand(
    Guid Id,
    Optional<string?> Label,
    Optional<string?> Formula,
    Optional<string?> Unit,
    Optional<int?> Scale)
    : ICommand<CalculatedMeasureDto>, ITransactionalRequest;
