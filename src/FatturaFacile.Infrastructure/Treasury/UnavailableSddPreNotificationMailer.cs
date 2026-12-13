// <copyright file="UnavailableSddPreNotificationMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Treasury.SddCollections;

namespace FatturaFacile.Infrastructure.Treasury;

/// <summary>Stands in until a mail transport is configured: the notice is recorded as failed, never as sent.</summary>
public sealed class UnavailableSddPreNotificationMailer : ISddPreNotificationMailer
{
    /// <summary>The error code.</summary>
    public const string UnavailableCode = "treasury_sdd_mail_unavailable";

    /// <inheritdoc/>
    public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken) =>
        Task.FromException(new ServiceUnavailableException(UnavailableCode, "No mail transport is configured to send advance notices."));
}
