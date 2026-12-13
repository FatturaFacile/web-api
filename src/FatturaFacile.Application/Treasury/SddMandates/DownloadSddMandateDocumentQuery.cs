// <copyright file="DownloadSddMandateDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Downloads the signed mandate.</summary>
/// <param name="Id">The mandate.</param>
public sealed record DownloadSddMandateDocumentQuery(Guid Id) : IQuery<SddMandateDocumentDto>;
