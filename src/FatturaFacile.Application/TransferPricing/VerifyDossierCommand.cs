// <copyright file="VerifyDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Records the verification of a dossier.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="Note">The note.</param>
public sealed record VerifyDossierCommand(Guid Id, string? Note) : ICommand<DossierDto>, ITransactionalRequest;
