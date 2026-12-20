// <copyright file="InProcessArubaGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.Aruba;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The in-process Aruba service: it is deterministic and offline.</summary>
public sealed class InProcessArubaGatewayTests
{
    private static readonly DateTimeOffset Start = new(2026, 3, 1, 8, 0, 0, TimeSpan.Zero);
    private readonly InProcessArubaGateway _gateway = new(new FixedTimeProvider(Start));

    /// <summary>A download job is ready at the first read, and the archive holds the published files and a placeholder for the rest.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Download_BuildsADeterministicArchive()
    {
        _gateway.Publish("in", "A1", "xml", "<xml/>"u8.ToArray());
        var request = new ArubaDownloadRequest("in", ["A1", "A2"], ["xml", "pdd"]);

        var job = await _gateway.RequestDownloadAsync(request, CancellationToken.None);
        var again = await _gateway.RequestDownloadAsync(request, CancellationToken.None);
        var poll = await _gateway.PollDownloadAsync(job, CancellationToken.None);
        var second = await _gateway.PollDownloadAsync(again, CancellationToken.None);

        Assert.Equal("SIM-JOB-000001", job);
        Assert.Equal("SIM-JOB-000002", again);
        Assert.Equal("ready", poll.Status);
        Assert.Equal(poll.Content!.Value.ToArray(), second.Content!.Value.ToArray());
        await using var archive = new ZipArchive(new MemoryStream(poll.Content.Value.ToArray()));
        Assert.Equal(["A1/xml", "A1/pdd", "A2/xml", "A2/pdd"], archive.Entries.Select(e => e.FullName));
        Assert.Equal("<xml/>", Read(archive, "A1/xml"));
        Assert.Equal("simulated pdd of A1", Read(archive, "A1/pdd"));
        Assert.Equal("failed", (await _gateway.PollDownloadAsync("unknown", CancellationToken.None)).Status);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.RequestDownloadAsync(null!, CancellationToken.None));
    }

    /// <summary>An invoice file is returned only after it was published, per direction and document.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task InvoiceFile_IsReturnedOnlyWhenPublished()
    {
        _gateway.Publish("in", "A1", "xml", new byte[] { 5 });

        Assert.Equal(new byte[] { 5 }, await _gateway.GetInvoiceFileAsync("A1", "in", "xml", CancellationToken.None));
        Assert.Null(await _gateway.GetInvoiceFileAsync("A1", "out", "xml", CancellationToken.None));
        Assert.Null(await _gateway.GetInvoiceFileAsync("A1", "in", "pdd", CancellationToken.None));
    }

    /// <summary>An answer is accepted by default, the state can be scripted and an unknown message is an error.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Esito_IsAcceptedUnlessScripted()
    {
        var receipt = await _gateway.SubmitEsitoAsync(new ArubaEsitoRequest("SDI1", "f.xml", "EC01", null, "1", 2026, 1), CancellationToken.None);
        var first = await _gateway.GetEsitoStateAsync(receipt.MessageId, CancellationToken.None);
        _gateway.SetEsitoState(receipt.MessageId, new ArubaEsitoState("error", "E", "Bad"));
        var scripted = await _gateway.GetEsitoStateAsync(receipt.MessageId, CancellationToken.None);

        Assert.Equal("SIM-EC-000001", receipt.MessageId);
        Assert.Equal("SDI1_EC_000001.xml", receipt.EsitoFilename);
        Assert.Equal("accepted", first.Status);
        Assert.Equal("error", scripted.Status);
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.GetEsitoStateAsync("nope", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.SubmitEsitoAsync(null!, CancellationToken.None));
    }

    /// <summary>A financial communication completes by default with a proof; state and proof can be scripted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FinancialCommunication_CompletesUnlessScripted()
    {
        var receipt = await _gateway.SubmitFinancialCommunicationAsync(new ArubaFinancialRequest("DTE", "a.zip", new byte[] { 1 }, null), CancellationToken.None);
        var state = await _gateway.GetFinancialCommunicationStateAsync(receipt.RequestId, CancellationToken.None);
        var proof = await _gateway.GetFinancialCommunicationProofAsync(receipt.RequestId, CancellationToken.None);
        _gateway.SetFinancialState(receipt.RequestId, new ArubaFinancialState("error", null, null, null, null, PddAvailable: false, Error: "Refused"));
        _gateway.SetFinancialProof(receipt.RequestId, new byte[] { 0xC8 });

        Assert.Equal("SIM-CF-000001", receipt.RequestId);
        Assert.Equal("SIM-CF-000001-FILE", receipt.FileId);
        Assert.Equal("completed", state.Status);
        Assert.Equal(Start.UtcDateTime, state.ReceiptAt);
        Assert.True(state.PddAvailable);
        Assert.StartsWith("%PDF-1.4", Encoding.UTF8.GetString(proof!), StringComparison.Ordinal);
        Assert.Equal("Refused", (await _gateway.GetFinancialCommunicationStateAsync(receipt.RequestId, CancellationToken.None)).Error);
        Assert.Equal(new byte[] { 0xC8 }, await _gateway.GetFinancialCommunicationProofAsync(receipt.RequestId, CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.GetFinancialCommunicationStateAsync("nope", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.SubmitFinancialCommunicationAsync(null!, CancellationToken.None));
    }

    /// <summary>An outage makes every call fail as an upstream failure until it is lifted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Outage_FailsEveryCall()
    {
        _gateway.Outage = "down";

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.PollDownloadAsync("x", CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.GetInvoiceFileAsync("x", "in", "xml", CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.GetFinancialCommunicationProofAsync("x", CancellationToken.None));
        _gateway.Outage = null;

        Assert.Equal("down", failure.Message);
        Assert.Equal("failed", (await _gateway.PollDownloadAsync("x", CancellationToken.None)).Status);
    }

    private static string Read(ZipArchive archive, string name)
    {
        using var reader = new StreamReader(archive.GetEntry(name)!.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
