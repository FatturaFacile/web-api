// <copyright file="ApproveProcedureDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Approves a draft procedure dossier; the dossier in force until now is superseded.</summary>
/// <param name="Id">The dossier.</param>
public sealed record ApproveProcedureDossierCommand(Guid Id) : ICommand<ProcedureDossierDto>, ITransactionalRequest;
