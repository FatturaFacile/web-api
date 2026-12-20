// <copyright file="ListDisposalCandidatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Lists the closed packages with a retention date, the first to expire first, with the reason why one cannot be disposed of yet.</summary>
/// <param name="OnlyEligible">True to list only the packages that can be disposed of now.</param>
public sealed record ListDisposalCandidatesQuery(bool OnlyEligible) : IRequest<IReadOnlyList<DisposalCandidateDto>>;
