// <copyright file="GetArubaDownloadFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the archive of a download request.</summary>
/// <param name="Id">The download request.</param>
public sealed record GetArubaDownloadFileQuery(Guid Id) : IRequest<ArubaFileDto>;
