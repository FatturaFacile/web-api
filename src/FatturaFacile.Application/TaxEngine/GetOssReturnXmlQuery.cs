// <copyright file="GetOssReturnXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Gets the exported XML of a return.</summary>
/// <param name="Id">The return.</param>
public sealed record GetOssReturnXmlQuery(Guid Id) : IRequest<OssXmlDownload>;
