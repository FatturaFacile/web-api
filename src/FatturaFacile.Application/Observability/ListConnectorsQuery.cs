// <copyright file="ListConnectorsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Every connector, with technical details.</summary>
public sealed record ListConnectorsQuery : IRequest<IReadOnlyList<ConnectorDto>>;
