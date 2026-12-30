// <copyright file="AreaFeeInstalmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>An instalment of a fee.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Sequence">The position.</param>
/// <param name="DueOn">The due date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="PaidAmount">The paid amount.</param>
/// <param name="Status">The status.</param>
public sealed record AreaFeeInstalmentDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("sequence")] int Sequence,
    [property: JsonPropertyName("due_on")] DateOnly DueOn,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("paid_amount")] decimal PaidAmount,
    [property: JsonPropertyName("status")] string Status);
