// <copyright file="UnavailableStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>
/// Interim <see cref="IStatementMailer"/>: the platform has no mail transport yet, so sending a statement fails with a
/// 503 problem. Replace it (the registration uses "TryAdd") when a mail transport is available.
/// </summary>
public sealed class UnavailableStatementMailer : IStatementMailer
{
    /// <summary>
    /// The code of the problem raised when no mail transport is configured.
    /// </summary>
    public const string UnavailableCode = "statement_mail_unavailable";

    /// <inheritdoc/>
    public Task SendAsync(ContactStatementDto statement, string recipient, CancellationToken cancellationToken) =>
        Task.FromException(new ServiceUnavailableException(UnavailableCode, "No mail transport is configured to send account statements."));
}
