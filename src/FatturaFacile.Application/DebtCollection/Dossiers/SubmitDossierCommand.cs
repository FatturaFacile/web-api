// <copyright file="SubmitDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Hands a generated dossier to the enforcement office and records it as submitted.</summary>
/// <param name="Id">The dossier.</param>
public sealed record SubmitDossierCommand(Guid Id) : ICommand<DossierDto>, ITransactionalRequest;
