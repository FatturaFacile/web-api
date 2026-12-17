// <copyright file="GetEvidenceFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Reads the content of an evidence.</summary>
/// <param name="Id">The evidence.</param>
public sealed record GetEvidenceFileQuery(Guid Id) : IRequest<EvidenceDownload>;
