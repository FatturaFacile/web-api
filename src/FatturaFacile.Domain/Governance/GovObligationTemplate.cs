// <copyright file="GovObligationTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>A seeded template of the compliance calendar.</summary>
/// <param name="Framework">The framework.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Key">The key that makes seeding idempotent.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="LegalReference">The legal reference.</param>
/// <param name="Recurrence">How often it recurs.</param>
/// <param name="ReminderDays">The days of notice.</param>
public sealed record GovObligationTemplate(string Framework, string Jurisdiction, string Key, string Title, string Description, string LegalReference, string Recurrence, int ReminderDays);
