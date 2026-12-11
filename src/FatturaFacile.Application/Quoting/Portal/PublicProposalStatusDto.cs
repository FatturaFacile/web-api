// <copyright file="PublicProposalStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The outcome of an action of the customer on a proposal.
/// </summary>
/// <param name="Status">The outcome, for example "rejected".</param>
public sealed record PublicProposalStatusDto(string Status);
