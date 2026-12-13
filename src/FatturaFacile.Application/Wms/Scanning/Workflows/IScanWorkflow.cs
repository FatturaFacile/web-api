// <copyright file="IScanWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Decoding;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// A guided warehouse flow.
/// </summary>
public interface IScanWorkflow
{
    /// <summary>Gets the flow name.</summary>
    public string Workflow { get; }

    /// <summary>Checks one scan without changing anything.</summary>
    /// <param name="data">The data.</param>
    /// <param name="scan">The decoded scan.</param>
    /// <param name="resolution">The records of the scan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict.</returns>
    public Task<ScanVerdict> VerifyAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken);

    /// <summary>Posts the step inside the caller's transaction.</summary>
    /// <param name="data">The data.</param>
    /// <param name="context">The identity of the step.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict.</returns>
    public Task<ScanVerdict> CommitAsync(ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken);
}
