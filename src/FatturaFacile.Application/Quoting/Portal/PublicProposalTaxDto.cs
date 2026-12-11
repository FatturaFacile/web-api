// <copyright file="PublicProposalTaxDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The tax of one rate on the public proposal.
/// </summary>
/// <param name="Rate">The rate in percent.</param>
/// <param name="Net">The net amount taxed at the rate.</param>
/// <param name="Tax">The tax.</param>
public sealed record PublicProposalTaxDto(string Rate, string Net, string Tax);
