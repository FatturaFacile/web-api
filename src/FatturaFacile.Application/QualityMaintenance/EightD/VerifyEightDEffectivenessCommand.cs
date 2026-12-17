// <copyright file="VerifyEightDEffectivenessCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Records whether the corrective actions of an 8D report worked.</summary>
/// <param name="Id">The report.</param>
/// <param name="Result">effective or not_effective.</param>
/// <param name="Notes">The notes.</param>
public sealed record VerifyEightDEffectivenessCommand(Guid Id, Optional<string?> Result, Optional<string?> Notes) : ICommand<EightDDto>, ITransactionalRequest;
