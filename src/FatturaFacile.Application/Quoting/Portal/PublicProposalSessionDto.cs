// <copyright file="PublicProposalSessionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The session the PIN of a proposal opened.
/// </summary>
/// <param name="Session">The session token, to send in the "X-Proposal-Session" header.</param>
public sealed record PublicProposalSessionDto(string Session);
