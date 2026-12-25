// <copyright file="GetStatutoryDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Gets a dossier with its statements and notes.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetStatutoryDossierQuery(Guid Id) : IQuery<DossierDetailDto>;
