// <copyright file="ConsentChainStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// The integrity of the hash chain of the consent ledger.
/// </summary>
/// <param name="IsIntact">Whether every entry links to the previous one with a matching hash.</param>
/// <param name="FirstBrokenSequence">The sequence of the first broken entry, when the chain is not intact.</param>
public sealed record ConsentChainStatusDto(bool IsIntact, int? FirstBrokenSequence);
