// <copyright file="GovSodScanResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The outcome of a scan of the memberships.</summary>
/// <param name="Members">The active members compared.</param>
/// <param name="Open">The open violations.</param>
/// <param name="Excepted">The excepted violations.</param>
/// <param name="Resolved">The resolved violations.</param>
public sealed record GovSodScanResultDto(int Members, int Open, int Excepted, int Resolved);
