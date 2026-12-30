// <copyright file="DeleteStatutoryDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Deletes a dossier that is not locked, with its notes.</summary>
/// <param name="Id">The dossier.</param>
public sealed record DeleteStatutoryDossierCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
