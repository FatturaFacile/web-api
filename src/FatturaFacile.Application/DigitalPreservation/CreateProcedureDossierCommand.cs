// <copyright file="CreateProcedureDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Writes a new draft version of the procedure dossier.</summary>
/// <param name="Title">The title.</param>
/// <param name="OrganisationDescription">The description of the organisation.</param>
/// <param name="Responsibilities">The responsibilities.</param>
/// <param name="ProcessDescription">The description of the process.</param>
/// <param name="TechnicalDescription">The technical description.</param>
/// <param name="SecurityMeasures">The security measures.</param>
/// <param name="PeriodicCheckPolicy">The policy of the periodic checks.</param>
/// <param name="ValidFrom">The first day the dossier applies.</param>
public sealed record CreateProcedureDossierCommand(
    string? Title,
    string? OrganisationDescription,
    string? Responsibilities,
    string? ProcessDescription,
    string? TechnicalDescription,
    string? SecurityMeasures,
    string? PeriodicCheckPolicy,
    DateOnly? ValidFrom) : ICommand<ProcedureDossierDto>, ITransactionalRequest;
