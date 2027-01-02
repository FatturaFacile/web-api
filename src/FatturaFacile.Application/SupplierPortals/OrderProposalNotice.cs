// <copyright file="OrderProposalNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The message about a change proposal.</summary>
/// <param name="Email">The address.</param>
/// <param name="Name">The name of the recipient.</param>
/// <param name="SupplierName">The supplier.</param>
/// <param name="OrderNumber">The order.</param>
/// <param name="ProposalId">The proposal.</param>
/// <param name="Status">PENDING for the buyers, APPROVED or REJECTED for the supplier.</param>
/// <param name="Reason">The reason of the buyer.</param>
/// <param name="Locale">The language of the recipient.</param>
public sealed record OrderProposalNotice(string Email, string Name, string SupplierName, string OrderNumber, Guid ProposalId, string Status, string? Reason, string? Locale);
