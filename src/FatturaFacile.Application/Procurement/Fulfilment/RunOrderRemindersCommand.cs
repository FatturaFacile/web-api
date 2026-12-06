// <copyright file="RunOrderRemindersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Sends the automatic reminders that are due for the overdue orders of the tenant.
/// </summary>
public sealed record RunOrderRemindersCommand : ICommand<OrderReminderRunDto>, ITransactionalRequest;
