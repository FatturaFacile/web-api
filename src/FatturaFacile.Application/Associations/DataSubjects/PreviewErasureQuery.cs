// <copyright file="PreviewErasureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Tells what an erasure would have to keep.</summary>
/// <param name="Id">The request.</param>
public sealed record PreviewErasureQuery(Guid Id) : IRequest<ErasurePreviewDto>;
