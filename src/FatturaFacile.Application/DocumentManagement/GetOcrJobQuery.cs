// <copyright file="GetOcrJobQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads an OCR job by its identifier.</summary>
/// <param name="Id">The job.</param>
/// <param name="IncludeText">True to send the recognised text as well.</param>
public sealed record GetOcrJobQuery(Guid Id, bool IncludeText) : IRequest<DmsOcrJobDto>;
