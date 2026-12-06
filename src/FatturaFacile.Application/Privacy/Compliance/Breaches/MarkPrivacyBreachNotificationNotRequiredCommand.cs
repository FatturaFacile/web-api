// <copyright file="MarkPrivacyBreachNotificationNotRequiredCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Declares that the authority does not need to be notified ("POST /api/v1/settings/privacy/breaches/{id}/notification-not-required").
/// </summary>
/// <param name="Id">The breach identifier.</param>
/// <param name="Reason">The reason (the accountability record).</param>
public sealed record MarkPrivacyBreachNotificationNotRequiredCommand(Guid Id, string? Reason) : ICommand<PrivacyDataBreachDto>, ITransactionalRequest;
