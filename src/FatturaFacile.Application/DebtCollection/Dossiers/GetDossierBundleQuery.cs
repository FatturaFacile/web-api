// <copyright file="GetDossierBundleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Builds the ZIP bundle of a dossier: the request, the notices and a manifest.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetDossierBundleQuery(Guid Id) : IQuery<NoticeFileDto>;
