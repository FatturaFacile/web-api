// <copyright file="GetOcrSourceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Reads the source file of a job; the signature of the link is the only credential, so the company is found from the job.</summary>
/// <param name="JobId">The job.</param>
public sealed record GetOcrSourceQuery(Guid JobId) : IRequest<DmsFileDto>;
