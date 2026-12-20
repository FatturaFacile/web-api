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
public sealed class InProcessArubaGateway(TimeProvider clock) : IArubaGateway, IArubaSimulator
{
    private const int DefaultPageSize = 10;
    private const int SimulatedUsedSpaceKb = 2048;
    private const int SimulatedMaxSpaceKb = 1_048_576;
    private const string SimulatedDocType = "FPR12";
    private const string SimulatedInvoiceType = "TD01";
    private static readonly DateTimeOffset ArchiveTimestamp = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly ConcurrentDictionary<string, ArubaRemoteInvoice> _catalog = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ArubaInvoiceState> _states = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, List<ArubaNotificationFile>> _notifications = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ArubaNotificationFile> _notificationFiles = new(StringComparer.Ordinal);

    private readonly ConcurrentDictionary<string, List<ArubaRemoteMulticedente>> _multicedenti = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte[]> _archives = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte[]> _files = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ArubaEsitoState?> _esiti = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ArubaFinancialState?> _financial = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte[]> _proofs = new(StringComparer.Ordinal);
    private long _sequence;

    /// <summary>Gets or sets a message that makes every call fail as if Aruba could not be reached; <see langword="null"/> means available.</summary>
    public string? Outage { get; set; }

    /// <summary>Gets or sets a value indicating whether the usage report of the companies stays in preparation, as Aruba does for a while.</summary>
    public bool ReportPending { get; set; }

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

    /// <inheritdoc/>
    public Task<ArubaRemotePage> FindInvoicesAsync(ArubaInvoiceSearch search, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(search);
        EnsureAvailable();
        var found = _catalog.Values
            .Where(invoice => Matches(invoice, search))
            .OrderByDescending(invoice => invoice.CreatedAt)
            .ThenBy(invoice => invoice.Id, StringComparer.Ordinal)
            .ToList();
        var size = search.Size ?? DefaultPageSize;
        var page = search.Page ?? 1;
        var content = found.Skip((page - 1) * size).Take(size).ToList();
        return Task.FromResult(new ArubaRemotePage(content, page, size, (found.Count + size - 1) / size, found.Count));
    }

    /// <inheritdoc/>
    public Task<ArubaInvoiceState?> GetInvoiceStateAsync(string arubaId, string direction, CancellationToken cancellationToken)
    {
        EnsureAvailable();
        return Task.FromResult(_states.TryGetValue(StateKey(direction, arubaId), out var state) ? state : null);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ArubaNotificationFile>> ListNotificationsAsync(string arubaId, string direction, CancellationToken cancellationToken)
    {
        EnsureAvailable();
        IReadOnlyList<ArubaNotificationFile> result = [];
        if (_notifications.TryGetValue(StateKey(direction, arubaId), out var list))
        {
            lock (list)
            {
                result = [.. list.OrderBy(n => n.NotifiedAt).ThenBy(n => n.Filename, StringComparer.Ordinal)];
            }
        }

        return Task.FromResult(result);
    }

    /// <inheritdoc/>
    public Task<ArubaNotificationFile?> GetNotificationAsync(string direction, string filename, CancellationToken cancellationToken)
    {
        EnsureAvailable();
        return Task.FromResult(_notificationFiles.TryGetValue(StateKey(direction, filename), out var file) ? file : null);
    }

    /// <inheritdoc/>
    public Task<ArubaUploadReceipt> UploadInvoiceAsync(ArubaUploadRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureAvailable();
        var arubaId = NextId("SIM-OUT");
        var now = clock.GetUtcNow().UtcDateTime;
        var sdiId = "SIM-SDI-" + arubaId[^6..];
        var empty = new ArubaPartyDto(Description: null, VatCode: null, FiscalCode: null);
        _catalog[StateKey(ArubaDirections.Out, arubaId)] = new ArubaRemoteInvoice(
            arubaId,
            ArubaDirections.Out,
            request.Filename,
            sdiId,
            ArubaInvoiceStatuses.Sent,
            StatusCode: null,
            StatusDescription: null,
            SimulatedDocType,
            SimulatedInvoiceType,
            empty,
            empty,
            InvoiceNumber: null,
            InvoiceDate: null,
            TotalDocument: null,
            request.Filename.EndsWith(".p7m", StringComparison.OrdinalIgnoreCase),
            PddAvailable: false,
            now,
            now);
        _states[StateKey(ArubaDirections.Out, arubaId)] = new ArubaInvoiceState(ArubaInvoiceStatuses.Sent, StatusCode: null, StatusDescription: null, sdiId, PddAvailable: false, [], now);
        Publish(ArubaDirections.Out, arubaId, ArubaDownloadTypes.Xml, request.Content);
        return Task.FromResult(new ArubaUploadReceipt(arubaId, request.Filename));
    }

    /// <inheritdoc/>
    public Task<ArubaConnectionResult> TestConnectionAsync(ArubaAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        EnsureAvailable();
        if (string.IsNullOrWhiteSpace(account.Username) || string.IsNullOrWhiteSpace(account.Password))
        {
            return Task.FromResult(ArubaConnectionResult.Refused("The user name and the password are required."));
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var info = new Dictionary<string, string?>(StringComparer.Ordinal) { ["username"] = account.Username, ["environment"] = account.Environment };
        return Task.FromResult(new ArubaConnectionResult(
            Ok: true,
            Error: null,
            NextId("SIM-AT"),
            now.AddMinutes(30),
            NextId("SIM-RT"),
            now.AddHours(6),
            info,
            SimulatedUsedSpaceKb,
            SimulatedMaxSpaceKb));
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ArubaRemoteMulticedente>> ListMulticedentiAsync(ArubaAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        EnsureAvailable();
        return Task.FromResult(Companies(account));
    }

    /// <inheritdoc/>
    public Task<ArubaMulticedentiReport> GetMulticedentiReportAsync(ArubaAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        EnsureAvailable();
        if (ReportPending)
        {
            return Task.FromResult(new ArubaMulticedentiReport(Ready: false, []));
        }

        var usage = Companies(account)
            .Select(company => new ArubaMulticedenteUsage(
                company.Id,
                company.UsedSpaceKb,
                company.VatCode is null ? 0 : _catalog.Values.Count(invoice => Same(company.VatCode, invoice.Sender.VatCode) || Same(company.VatCode, invoice.Receiver.VatCode))))
            .ToList();
        return Task.FromResult(new ArubaMulticedentiReport(Ready: true, usage));
    }

    /// <inheritdoc/>
    public void PublishMulticedente(string username, ArubaRemoteMulticedente multicedente)
    {
        ArgumentNullException.ThrowIfNull(username);
        ArgumentNullException.ThrowIfNull(multicedente);
        var list = _multicedenti.GetOrAdd(username, _ => []);
        lock (list)
        {
            _ = list.RemoveAll(item => string.Equals(item.Id, multicedente.Id, StringComparison.Ordinal));
            list.Add(multicedente);
        }
    }

    /// <inheritdoc/>
    public ArubaRemoteInvoice PublishReceivedInvoice(ArubaSimulatedInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var arubaId = NextId("SIM-IN");
        var now = clock.GetUtcNow().UtcDateTime;
        var remote = new ArubaRemoteInvoice(
            arubaId,
            ArubaDirections.In,
            invoice.Filename,
            invoice.SdiId,
            ArubaInvoiceStatuses.Received,
            StatusCode: null,
            StatusDescription: null,
            SimulatedDocType,
            SimulatedInvoiceType,
            invoice.Sender,
            invoice.Receiver,
            invoice.InvoiceNumber,
            invoice.InvoiceDate,
            invoice.TotalDocument,
            invoice.Filename.EndsWith(".p7m", StringComparison.OrdinalIgnoreCase),
            PddAvailable: false,
            now,
            now);
        _catalog[StateKey(ArubaDirections.In, arubaId)] = remote;
        _states[StateKey(ArubaDirections.In, arubaId)] = new ArubaInvoiceState(ArubaInvoiceStatuses.Received, StatusCode: null, StatusDescription: null, invoice.SdiId, PddAvailable: false, [], now);
        Publish(ArubaDirections.In, arubaId, ArubaDownloadTypes.Xml, invoice.Xml);
        return remote;
    }

    /// <inheritdoc/>
    public void PublishNotification(string direction, string arubaId, ArubaNotificationFile notification)
    {
        ArgumentNullException.ThrowIfNull(direction);
        ArgumentNullException.ThrowIfNull(arubaId);
        ArgumentNullException.ThrowIfNull(notification);
        var list = _notifications.GetOrAdd(StateKey(direction, arubaId), _ => []);
        lock (list)
        {
            _ = list.RemoveAll(n => string.Equals(n.Filename, notification.Filename, StringComparison.Ordinal));
            list.Add(notification);
        }

        _notificationFiles[StateKey(direction, notification.Filename)] = notification;
        if (string.Equals(direction, ArubaDirections.Out, StringComparison.Ordinal)
            && ArubaNotificationTypes.StatusFor(notification.NotifyType, notification.OutcomeCode) is { } status
            && _states.TryGetValue(StateKey(direction, arubaId), out var state))
        {
            var changed = state with { Status = status, UpdatedAt = notification.NotifiedAt };
            _states[StateKey(direction, arubaId)] = changed;
            if (_catalog.TryGetValue(StateKey(direction, arubaId), out var current))
            {
                _catalog[StateKey(direction, arubaId)] = current with { Status = status, UpdatedAt = changed.UpdatedAt };
            }
        }
    }

    /// <summary>Decides the state the next reads of an invoice return.</summary>
    /// <param name="direction">The direction of the invoice.</param>
    /// <param name="arubaId">The identifier of the invoice at Aruba.</param>
    /// <param name="state">The state.</param>
    public void SetInvoiceState(string direction, string arubaId, ArubaInvoiceState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        _states[StateKey(direction, arubaId)] = state;
    }

    private static string FileKey(string direction, string arubaId, string documentType) => $"{direction}/{arubaId}/{documentType}";

    private static string StateKey(string direction, string name) => $"{direction}/{name}";

    private static bool Matches(ArubaRemoteInvoice invoice, ArubaInvoiceSearch search) =>
        MatchesDates(invoice, search) && MatchesParties(invoice, search) && Same(search.Status, invoice.Status) && Same(search.DocumentType, invoice.DocType);

    private static bool MatchesDates(ArubaRemoteInvoice invoice, ArubaInvoiceSearch search) =>
        string.Equals(invoice.Direction, search.Direction, StringComparison.Ordinal)
        && Within(DateOnly.FromDateTime(invoice.CreatedAt), search.CreationStartDate, search.CreationEndDate)
        && Within(DateOnly.FromDateTime(invoice.UpdatedAt), search.ModifiedStartDate, search.ModifiedEndDate);

    private static bool MatchesParties(ArubaRemoteInvoice invoice, ArubaInvoiceSearch search) =>
        Same(search.SenderVatCode, invoice.Sender.VatCode)
        && Same(search.SenderFiscalCode, invoice.Sender.FiscalCode)
        && Same(search.ReceiverVatCode, invoice.Receiver.VatCode)
        && Same(search.ReceiverFiscalCode, invoice.Receiver.FiscalCode);

    private static bool Within(DateOnly day, DateOnly? from, DateOnly? to) => (from is null || day >= from) && (to is null || day <= to);

    private static bool Same(string? wanted, string? actual) => wanted is null || string.Equals(wanted, actual, StringComparison.OrdinalIgnoreCase);

    private static UpstreamFailureException Unknown(string what) =>
        new("aruba_unknown_reference", $"Aruba does not know the {what}.");

    private IReadOnlyList<ArubaRemoteMulticedente> Companies(ArubaAccount account)
    {
        var own = new ArubaRemoteMulticedente(
            "SIM-MC-" + (account.VatCode ?? "OWN"),
            account.CountryCode,
            account.VatCode,
            "Simulated company",
            "active",
            SimulatedUsedSpaceKb,
            ArchiveTimestamp.UtcDateTime);
        List<ArubaRemoteMulticedente> companies = [own];
        if (_multicedenti.TryGetValue(account.Username ?? string.Empty, out var published))
        {
            lock (published)
            {
                companies.AddRange(published.OrderBy(item => item.Id, StringComparer.Ordinal));
            }
        }

        return companies;
    }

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
