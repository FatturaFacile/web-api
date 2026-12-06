// <copyright file="NotifyPrivacyBreachAuthorityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Records the notification of the supervisory authority ("POST /api/v1/settings/privacy/breaches/{id}/notify-authority").
/// </summary>
/// <param name="Id">The breach identifier.</param>
/// <param name="Regulation">"nLPD" (Swiss FDPIC) or "GDPR".</param>
/// <param name="NotifiedAt">When the authority was notified, now when <see langword="null"/>.</param>
/// <param name="DelayReason">The reason of a notification after the 72 hour deadline.</param>
public sealed record NotifyPrivacyBreachAuthorityCommand(Guid Id, string? Regulation, DateTime? NotifiedAt, string? DelayReason) : ICommand<PrivacyDataBreachDto>, ITransactionalRequest;
