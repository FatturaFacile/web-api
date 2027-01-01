// <copyright file="SendCrmActivityRemindersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Sends the due reminders of the open activities of the active company, each once.</summary>
public sealed record SendCrmActivityRemindersCommand : ICommand<int>;
