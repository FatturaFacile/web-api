// <copyright file="GetOssReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Gets a return with its lines.</summary>
/// <param name="Id">The return.</param>
public sealed record GetOssReturnQuery(Guid Id) : IRequest<OssReturnDto>;
