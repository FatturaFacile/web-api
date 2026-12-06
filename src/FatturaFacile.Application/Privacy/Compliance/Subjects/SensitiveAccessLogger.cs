// <copyright file="SensitiveAccessLogger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Records the reads and exports of sensitive personal data (Swiss DPOOP art. 4).
/// </summary>
/// <param name="logs">The access log repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
public sealed class SensitiveAccessLogger(IRepository<PrivacySensitiveAccessLog> logs, IDateTimeProvider clock, ICurrentUserService currentUser)
{
    /// <summary>
    /// The data category of the exports of the data subject requests.
    /// </summary>
    public const string ExportCategory = "gdpr_exports";

    /// <summary>
    /// The action of a portable export.
    /// </summary>
    public const string PortabilityExportAction = "portability_export";

    /// <summary>
    /// The action of any other export.
    /// </summary>
    public const string ExportAction = "export";

    /// <summary>
    /// Adds a line to the access log; the caller saves it.
    /// </summary>
    /// <param name="subjectType">The kind of subject.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="dataCategory">The category of the data.</param>
    /// <param name="action">The action.</param>
    /// <param name="ipAddress">The IP address of the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the line is added.</returns>
    public Task RecordAsync(string subjectType, string subjectId, string dataCategory, string action, string? ipAddress, CancellationToken cancellationToken)
    {
        var line = new PrivacySensitiveAccessLog(subjectType, subjectId, dataCategory, action, clock.UtcNow);
        line.AttributeTo(currentUser.UserId, ipAddress);
        return logs.AddAsync(line, cancellationToken);
    }
}
