// <copyright file="NotifyPrivacyBreachSubjectsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Records the notification of the data subjects ("POST /api/v1/settings/privacy/breaches/{id}/notify-subjects").
/// </summary>
/// <param name="Id">The breach identifier.</param>
/// <param name="NotifiedAt">When the data subjects were notified, now when <see langword="null"/>.</param>
public sealed record NotifyPrivacyBreachSubjectsCommand(Guid Id, DateTime? NotifiedAt) : ICommand<PrivacyDataBreachDto>, ITransactionalRequest;
