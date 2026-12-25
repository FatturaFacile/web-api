// <copyright file="GetStatutoryPreviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The ministerial style preview of a dossier.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetStatutoryPreviewQuery(Guid Id) : IQuery<PreviewDto>;
