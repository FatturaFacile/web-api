// <copyright file="GetOcrJobQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Reads an extraction job with what was read and the link to its source file.</summary>
/// <param name="Id">The job.</param>
public sealed record GetOcrJobQuery(Guid Id) : IRequest<OcrJobDetailDto>;
