// <copyright file="ListPreservationChainQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the links of the preservation chain in order.</summary>
public sealed record ListPreservationChainQuery : IRequest<IReadOnlyList<DmsPreservationLinkDto>>;
