// <copyright file="CampaignMessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The message one recipient of a list would receive.</summary>
/// <param name="Position">The position of the recipient, from zero.</param>
/// <param name="Total">The number of recipients.</param>
/// <param name="Address">The address.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
/// <param name="SuppressionReason">Why nothing would be sent, or <see langword="null"/>.</param>
/// <param name="EmptyFields">The fields used by the text that are empty for this recipient.</param>
public sealed record CampaignMessageDto(
    int Position,
    int Total,
    string Address,
    string Subject,
    string Body,
    string? SuppressionReason,
    IReadOnlyList<string> EmptyFields);
