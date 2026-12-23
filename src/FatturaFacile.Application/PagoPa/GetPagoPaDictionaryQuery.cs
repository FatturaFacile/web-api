// <copyright file="GetPagoPaDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Gets the values the screens of PagoPA offer.</summary>
public sealed record GetPagoPaDictionaryQuery : IRequest<PagoPaDictionaryDto>;
