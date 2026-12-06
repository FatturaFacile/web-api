// <copyright file="SrmRfqsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The request for quotation figures of the SRM dashboard.
/// </summary>
/// <param name="Open">The requests that are issued, published, open for bidding or under evaluation.</param>
/// <param name="AwaitingAward">The requests under evaluation.</param>
/// <param name="ExpiringSoon">The open requests whose response deadline falls in the next three days.</param>
public sealed record SrmRfqsDto(int Open, int AwaitingAward, int ExpiringSoon);
