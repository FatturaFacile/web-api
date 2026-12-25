// <copyright file="GetRunDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Gets the dossier of a run.</summary>
/// <param name="RunId">The run.</param>
public sealed record GetRunDossierQuery(Guid RunId) : IQuery<DossierDto>;
