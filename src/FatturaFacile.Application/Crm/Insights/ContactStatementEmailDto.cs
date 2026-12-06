// <copyright file="ContactStatementEmailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// The receipt of an e-mailed account statement.
/// </summary>
/// <param name="ContactId">The contact the statement belongs to.</param>
/// <param name="To">The recipient address.</param>
/// <param name="AsOf">The last day included in the statement.</param>
/// <param name="SentAt">When the statement was handed to the mail transport.</param>
/// <param name="TotalDue">The balance of the statement.</param>
public sealed record ContactStatementEmailDto(Guid ContactId, string To, DateTime AsOf, DateTime SentAt, decimal TotalDue);
