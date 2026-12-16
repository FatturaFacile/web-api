// <copyright file="GetDossierPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Renders the Betreibungsbegehren of a dossier as a PDF.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetDossierPdfQuery(Guid Id) : IQuery<NoticeFileDto>;
