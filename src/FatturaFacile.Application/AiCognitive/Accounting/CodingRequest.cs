// <copyright file="CodingRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// The transaction whose account, VAT code and cost center are proposed.
/// </summary>
/// <param name="Description">The description of the transaction.</param>
/// <param name="Amount">The amount, if known.</param>
/// <param name="Counterparty">The counterparty, if known.</param>
/// <param name="SourceType">The type of the source.</param>
/// <param name="SourceReference">The reference of the source.</param>
public sealed record CodingRequest(string Description, decimal? Amount, string? Counterparty, string SourceType, string? SourceReference);
