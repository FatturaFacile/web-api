// <copyright file="OrderReminderRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The outcome of the run of the automatic reminders.
/// </summary>
/// <param name="Sent">The number of reminders that were sent.</param>
public sealed record OrderReminderRunDto(int Sent);
