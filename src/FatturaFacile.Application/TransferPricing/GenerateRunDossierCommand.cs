// <copyright file="GenerateRunDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Builds and stores the dossier of a run.</summary>
/// <param name="RunId">The run.</param>
public sealed record GenerateRunDossierCommand(Guid RunId) : ICommand<DossierDto>, ITransactionalRequest;
