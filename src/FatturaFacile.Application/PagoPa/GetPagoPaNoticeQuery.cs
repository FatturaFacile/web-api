// <copyright file="GetPagoPaNoticeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Renders the payment notice of a debt position as a PDF.</summary>
/// <param name="Id">The debt position.</param>
public sealed record GetPagoPaNoticeQuery(Guid Id) : IRequest<PagoPaExportFile>;
