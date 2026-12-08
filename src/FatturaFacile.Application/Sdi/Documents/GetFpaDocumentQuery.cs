// <copyright file="GetFpaDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Reads an envelope with its timeline.
/// </summary>
/// <param name="Id">The envelope.</param>
public sealed record GetFpaDocumentQuery(Guid Id) : IRequest<FpaDocumentDetailDto>;
