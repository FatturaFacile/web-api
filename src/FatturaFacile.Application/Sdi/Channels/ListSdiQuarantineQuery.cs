// <copyright file="ListSdiQuarantineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Lists the latest quarantined messages of the current tenant. Owners and administrators only.
/// </summary>
public sealed record ListSdiQuarantineQuery : IRequest<IReadOnlyList<SdiInboundLogDto>>;
