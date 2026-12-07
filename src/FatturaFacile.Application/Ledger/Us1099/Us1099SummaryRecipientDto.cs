// <copyright file="Us1099SummaryRecipientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// The 1099 position of a recipient during a year: what was paid per box and whether the recipient has to receive a return.
/// </summary>
/// <param name="RecipientId">The recipient.</param>
/// <param name="Name">The name of the recipient.</param>
/// <param name="TinLast4">The last four digits of the taxpayer identification number.</param>
/// <param name="DefaultForm">The default form of the recipient.</param>
/// <param name="IsExempt">Whether the recipient is exempt from reporting.</param>
/// <param name="MissingTin">Whether no taxpayer identification number is stored.</param>
/// <param name="MissingW9">Whether no W-9 was received.</param>
/// <param name="PaymentsCount">The number of payments of the year.</param>
/// <param name="TotalAmount">The total amount of the year.</param>
/// <param name="Reportable">Whether the recipient is not exempt and a box reaches its threshold.</param>
/// <param name="Boxes">The totals per form and box.</param>
public sealed record Us1099SummaryRecipientDto(
    Guid RecipientId,
    string Name,
    string? TinLast4,
    string DefaultForm,
    bool IsExempt,
    bool MissingTin,
    bool MissingW9,
    int PaymentsCount,
    string TotalAmount,
    bool Reportable,
    IReadOnlyList<Us1099SummaryBoxDto> Boxes);
