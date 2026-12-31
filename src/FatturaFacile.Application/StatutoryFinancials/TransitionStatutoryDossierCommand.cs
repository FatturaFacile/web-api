// <copyright file="TransitionStatutoryDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Locks, files or reopens a dossier.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="Target">locked, filed or draft.</param>
/// <param name="Reference">The reference of the filing.</param>
public sealed record TransitionStatutoryDossierCommand(Guid Id, string? Target, string? Reference) : ICommand<DossierSummaryDto>, ITransactionalRequest;
