// <copyright file="InProcessArubaGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Infrastructure.Aruba;

/// <summary>
/// The in-process Aruba service: it answers like the demo environment without any network call, so the module works and is tested
/// offline. Archives, messages and requests it accepts are kept in memory; the hooks of the simulator add invoice files and decide the
/// state of a message. It is deterministic: identifiers come from a counter and a job is ready at the first read.
/// </summary>
/// <param name="clock">The clock.</param>
public sealed class InProcessArubaGateway(TimeProvider clock) : IArubaGateway
{
    private static readonly DateTimeOffset ArchiveTimestamp = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly ConcurrentDictionary<string, byte[]> _archives = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte[]> _files = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ArubaEsitoState?> _esiti = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ArubaFinancialState?> _financial = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte[]> _proofs = new(StringComparer.Ordinal);
    private long _sequence;

    /// <summary>Gets or sets a message that makes every call fail as if Aruba could not be reached; <see langword="null"/> means available.</summary>
    public string? Outage { get; set; }

    /// <summary>Publishes a file of an invoice, as if Aruba kept it.</summary>
    /// <param name="direction">The direction of the invoice.</param>
    /// <param name="arubaId">The identifier of the file at Aruba.</param>
    /// <param name="documentType">The document, see <see cref="ArubaDownloadTypes"/>.</param>
    /// <param name="content">The file.</param>
    public void Publish(string direction, string arubaId, string documentType, ReadOnlyMemory<byte> content) =>
        _files[FileKey(direction, arubaId, documentType)] = content.ToArray();

    /// <summary>Decides the state the next reads of an answer of the buyer return.</summary>
    /// <param name="messageId">The message.</param>
    /// <param name="state">The state.</param>
    public void SetEsitoState(string messageId, ArubaEsitoState state) => _esiti[messageId] = state;

    /// <summary>Decides the state the next reads of a financial communication return.</summary>
    /// <param name="requestId">The request.</param>
    /// <param name="state">The state.</param>
    public void SetFinancialState(string requestId, ArubaFinancialState state) => _financial[requestId] = state;

    /// <summary>Publishes the proof of preservation of a financial communication.</summary>
    /// <param name="requestId">The request.</param>
    /// <param name="content">The file.</param>
    public void SetFinancialProof(string requestId, ReadOnlyMemory<byte> content) => _proofs[requestId] = content.ToArray();

    /// <inheritdoc/>
    public Task<string> RequestDownloadAsync(ArubaDownloadRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureAvailable();
        var jobId = NextId("SIM-JOB");
        _archives[jobId] = BuildArchive(request);
        return Task.FromResult(jobId);
    }

    /// <inheritdoc/>
    public Task<ArubaDownloadPoll> PollDownloadAsync(string jobId, CancellationToken cancellationToken)
    {
        EnsureAvailable();
        var poll = _archives.TryGetValue(jobId, out var archive) ? ArubaDownloadPoll.Done(archive) : ArubaDownloadPoll.Broken("Unknown job.");
        return Task.FromResult(poll);
    }

    /// <inheritdoc/>
    public Task<byte[]?> GetInvoiceFileAsync(string arubaId, string direction, string documentType, CancellationToken cancellationToken)
    {
        EnsureAvailable();
        return Task.FromResult(_files.TryGetValue(FileKey(direction, arubaId, documentType), out var file) ? file : null);
    }

    /// <inheritdoc/>
    public Task<ArubaEsitoReceipt> SubmitEsitoAsync(ArubaEsitoRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureAvailable();
        var messageId = NextId("SIM-EC");
        _esiti[messageId] = null;
        return Task.FromResult(new ArubaEsitoReceipt(messageId, $"{request.SdiId}_EC_{messageId[^6..]}.xml"));
    }

    /// <inheritdoc/>
    public Task<ArubaEsitoState> GetEsitoStateAsync(string messageId, CancellationToken cancellationToken)
    {
        EnsureAvailable();
        return _esiti.TryGetValue(messageId, out var state)
            ? Task.FromResult(state ?? new ArubaEsitoState(ArubaEsitoStatuses.Accepted, ErrorCode: null, ErrorDescription: null))
            : throw Unknown("message");
    }

    /// <inheritdoc/>
    public Task<ArubaFinancialReceipt> SubmitFinancialCommunicationAsync(ArubaFinancialRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureAvailable();
        var requestId = NextId("SIM-CF");
        _financial[requestId] = null;
        return Task.FromResult(new ArubaFinancialReceipt(requestId, requestId + "-FILE"));
    }

    /// <inheritdoc/>
    public Task<ArubaFinancialState> GetFinancialCommunicationStateAsync(string requestId, CancellationToken cancellationToken)
    {
        EnsureAvailable();
        return _financial.TryGetValue(requestId, out var state)
            ? Task.FromResult(state ?? new ArubaFinancialState(ArubaFinancialCommunicationStatuses.Completed, "OK", "OK", "OK", clock.GetUtcNow().UtcDateTime, PddAvailable: true, Error: null))
            : throw Unknown("request");
    }

    /// <inheritdoc/>
    public Task<byte[]?> GetFinancialCommunicationProofAsync(string requestId, CancellationToken cancellationToken)
    {
        EnsureAvailable();
        return Task.FromResult<byte[]?>(_proofs.TryGetValue(requestId, out var proof) ? proof : Encoding.UTF8.GetBytes("%PDF-1.4 simulated proof of preservation " + requestId));
    }

    private static string FileKey(string direction, string arubaId, string documentType) => $"{direction}/{arubaId}/{documentType}";

    private static UpstreamFailureException Unknown(string what) =>
        new("aruba_unknown_reference", $"Aruba does not know the {what}.");

    private byte[] BuildArchive(ArubaDownloadRequest request)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var arubaId in request.ArubaIds)
            {
                foreach (var type in request.Types)
                {
                    var entry = archive.CreateEntry($"{arubaId}/{type}", CompressionLevel.Optimal);
                    entry.LastWriteTime = ArchiveTimestamp;
                    var content = _files.TryGetValue(FileKey(request.Direction, arubaId, type), out var file) ? file : Encoding.UTF8.GetBytes($"simulated {type} of {arubaId}");
                    using var target = entry.Open();
                    target.Write(content);
                }
            }
        }

        return stream.ToArray();
    }

    private string NextId(string prefix) => $"{prefix}-{Interlocked.Increment(ref _sequence).ToString("D6", CultureInfo.InvariantCulture)}";

    private void EnsureAvailable()
    {
        if (Outage is { } message)
        {
            throw new UpstreamFailureException("aruba_unavailable", message);
        }
    }
}
