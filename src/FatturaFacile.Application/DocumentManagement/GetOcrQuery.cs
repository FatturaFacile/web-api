// <copyright file="GetOcrQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the OCR job of a document: the one of the current version, or else the latest.</summary>
/// <param name="Id">The document.</param>
/// <param name="IncludeText">True to send the recognised text as well.</param>
public sealed record GetOcrQuery(Guid Id, bool IncludeText) : IRequest<DmsOcrJobDto>;
