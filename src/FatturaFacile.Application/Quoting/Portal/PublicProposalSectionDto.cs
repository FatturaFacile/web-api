// <copyright file="PublicProposalSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// A section of the public proposal.
/// </summary>
/// <param name="Id">The section.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="PageBreakBefore">Whether the printed proposal starts a page here.</param>
/// <param name="Subtotal">The net subtotal of the chosen lines.</param>
public sealed record PublicProposalSectionDto(Guid Id, string Title, string? Description, bool PageBreakBefore, string Subtotal);
