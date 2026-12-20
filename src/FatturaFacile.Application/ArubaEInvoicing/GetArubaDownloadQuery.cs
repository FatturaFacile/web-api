// <copyright file="GetArubaDownloadQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Shows a download request; a request that is still waiting reads its job at Aruba first.</summary>
/// <param name="Id">The download request.</param>
public sealed record GetArubaDownloadQuery(Guid Id) : IRequest<ArubaDownloadDto>;
