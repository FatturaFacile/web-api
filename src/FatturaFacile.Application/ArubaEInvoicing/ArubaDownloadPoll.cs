// <copyright file="ArubaDownloadPoll.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The state of an archive job at Aruba.</summary>
/// <param name="Status">The state, see <see cref="ArubaDownloadStatuses"/>; "requested" while Aruba is working.</param>
/// <param name="Content">The archive, once it is ready.</param>
/// <param name="Error">Why the archive could not be prepared.</param>
public sealed record ArubaDownloadPoll(string Status, ReadOnlyMemory<byte>? Content, string? Error)
{
    /// <summary>Gets the state of a job that is still running.</summary>
    public static ArubaDownloadPoll Working { get; } = new(ArubaDownloadStatuses.Requested, Content: null, Error: null);

    /// <summary>Creates the state of a job that finished.</summary>
    /// <param name="content">The archive.</param>
    /// <returns>The state.</returns>
    public static ArubaDownloadPoll Done(ReadOnlyMemory<byte> content) => new(ArubaDownloadStatuses.Ready, content, Error: null);

    /// <summary>Creates the state of a job that failed.</summary>
    /// <param name="error">Why it failed.</param>
    /// <returns>The state.</returns>
    public static ArubaDownloadPoll Broken(string error) => new(ArubaDownloadStatuses.Failed, Content: null, error);
}
