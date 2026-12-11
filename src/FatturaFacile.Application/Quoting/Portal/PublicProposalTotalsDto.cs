// <copyright file="PublicProposalTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The totals of the public proposal; the cost and the margin are never shown to the customer.
/// </summary>
/// <param name="Net">The net total.</param>
/// <param name="Tax">The tax.</param>
/// <param name="Gross">The gross total.</param>
/// <param name="Rounding">The cash rounding.</param>
/// <param name="Payable">The payable total.</param>
public sealed record PublicProposalTotalsDto(string Net, string Tax, string Gross, string Rounding, string Payable);
