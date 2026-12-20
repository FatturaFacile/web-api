// <copyright file="ListDisposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Lists the packages that were disposed of, the latest first.</summary>
public sealed record ListDisposalsQuery : IRequest<IReadOnlyList<DisposalDto>>;
