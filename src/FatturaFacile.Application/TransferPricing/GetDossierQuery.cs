// <copyright file="GetDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Gets a dossier.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetDossierQuery(Guid Id) : IQuery<DossierDto>;
