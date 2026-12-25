// <copyright file="RecipientF24PreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The F24 of the compensations paid in a month.</summary>
/// <param name="Month">The month, "yyyy-MM".</param>
/// <param name="DueDate">The earliest due date.</param>
/// <param name="Lines">The totals.</param>
/// <param name="Total">The sum of the totals.</param>
public sealed record RecipientF24PreviewDto(string Month, DateOnly? DueDate, IReadOnlyList<RecipientF24PreviewLineDto> Lines, decimal Total);
