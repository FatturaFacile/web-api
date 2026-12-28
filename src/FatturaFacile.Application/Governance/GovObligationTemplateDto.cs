// <copyright file="GovObligationTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A template of the compliance calendar.</summary>
/// <param name="Key">The key.</param>
/// <param name="Framework">The framework.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="LegalReference">The legal reference.</param>
/// <param name="Recurrence">How often it recurs.</param>
/// <param name="ReminderDays">The days of notice.</param>
/// <param name="AlreadySeeded">Whether the company already has it.</param>
public sealed record GovObligationTemplateDto(string Key, string Framework, string Jurisdiction, string Title, string Description, string LegalReference, string Recurrence, int ReminderDays, bool AlreadySeeded);
