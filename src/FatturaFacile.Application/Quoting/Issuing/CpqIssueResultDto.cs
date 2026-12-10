// <copyright file="CpqIssueResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Quotes;

namespace FatturaFacile.Application.Quoting.Issuing;

/// <summary>
/// The result of sending a revision: the token and the PIN are shown only now, they are stored hashed. A revision parked for
/// approval has neither.
/// </summary>
/// <param name="Quote">The revision.</param>
/// <param name="PortalToken">The token of the customer link.</param>
/// <param name="PortalUrl">The customer link.</param>
/// <param name="Pin">The PIN of the link, when requested.</param>
public sealed record CpqIssueResultDto(CpqQuoteDto Quote, string? PortalToken, string? PortalUrl, string? Pin);
