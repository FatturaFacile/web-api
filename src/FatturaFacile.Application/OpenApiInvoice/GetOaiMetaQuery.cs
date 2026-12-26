// <copyright file="GetOaiMetaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads the reference data.</summary>
public sealed record GetOaiMetaQuery : IRequest<OaiMetaDto>;
