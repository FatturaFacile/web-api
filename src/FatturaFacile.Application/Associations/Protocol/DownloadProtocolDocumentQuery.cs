// <copyright file="DownloadProtocolDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>The document attached to a protocol entry.</summary>
/// <param name="Id">The entry.</param>
public sealed record DownloadProtocolDocumentQuery(Guid Id) : IRequest<AssociationFileDto>;
