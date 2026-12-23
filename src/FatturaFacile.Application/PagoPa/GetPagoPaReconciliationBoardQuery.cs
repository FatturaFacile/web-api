// <copyright file="GetPagoPaReconciliationBoardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Gets what is still open in the reconciliation of the payments of PagoPA.</summary>
public sealed record GetPagoPaReconciliationBoardQuery : IRequest<PagoPaBoardDto>;
