// <copyright file="PreservationAccessLogger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Writes the access log of the preservation archive: who looked at what; the caller saves.</summary>
/// <param name="logs">The log lines.</param>
/// <param name="currentUser">The current user.</param>
public sealed class PreservationAccessLogger(IRepository<PreservationAccessLog> logs, ICurrentUserService currentUser)
{
    /// <summary>The action of a search of the preserved documents.</summary>
    public const string SearchAction = "search";

    /// <summary>The action of a listing of the packages.</summary>
    public const string ListAction = "list";

    /// <summary>The action of the reading of a package.</summary>
    public const string ViewAction = "view";

    /// <summary>The action of the export of a package.</summary>
    public const string ExportAction = "export";

    /// <summary>The action of the integrity check of a package.</summary>
    public const string VerifyAction = "verify";

    /// <summary>Adds a line to the log.</summary>
    /// <param name="packageId">The package the access was about, if any.</param>
    /// <param name="action">The action.</param>
    /// <param name="ipAddress">The address the request came from.</param>
    /// <param name="details">What was asked.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(Guid? packageId, string action, string? ipAddress, IReadOnlyDictionary<string, object?> details, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(details);
        var line = new PreservationAccessLog
        {
            PackageId = packageId,
            UserId = currentUser.UserId,
            Action = action,
            IpAddress = ipAddress,
            DetailsJson = PreservationJson.Write(details),
        };
        return logs.AddAsync(line, cancellationToken);
    }
}
