// <copyright file="InProcessArubaGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Infrastructure.Aruba;
using FatturaFacile.IntegrationTests.Ecommerce;

namespace FatturaFacile.IntegrationTests.Aruba;

/// <summary>
/// The simulated Aruba service: downloads, answers, communications, accounts, invoice searches and notifications.
/// </summary>
public sealed class InProcessArubaGatewayTests
{
    private static readonly DateTimeOffset Now = new(2026, 5, 6, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Downloads_PackThePublishedFilesAndAStandInForTheOthers()
    {
        var gateway = Gateway();
        gateway.Publish(ArubaDirections.In, "A-1", ArubaDownloadTypes.Xml, "<x/>"u8.ToArray());

        var job = await gateway.RequestDownloadAsync(new ArubaDownloadRequest(ArubaDirections.In, ["A-1"], [ArubaDownloadTypes.Xml, ArubaDownloadTypes.Pdd]), default);
        var poll = await gateway.PollDownloadAsync(job, default);

        await using var archive = new ZipArchive(new MemoryStream(poll.Content!.Value.ToArray()), ZipArchiveMode.Read);
        Assert.Equal(["<x/>", "simulated pdd of A-1"], archive.Entries.Select(Read));
        Assert.Equal("Unknown job.", (await gateway.PollDownloadAsync("nope", default)).Error);
        Assert.NotNull(await gateway.GetInvoiceFileAsync("A-1", ArubaDirections.In, ArubaDownloadTypes.Xml, default));
        Assert.Null(await gateway.GetInvoiceFileAsync("A-1", ArubaDirections.Out, ArubaDownloadTypes.Xml, default));
    }

    [Fact]
    public async Task AnswersAndCommunications_HaveADefaultStateUntilOneIsSet()
    {
        var gateway = Gateway();
        var answer = await gateway.SubmitEsitoAsync(new ArubaEsitoRequest("SDI-1", "a.xml", ArubaEsitoCodes.Accepted, null, null, null, null), default);
        var filing = await gateway.SubmitFinancialCommunicationAsync(
            new ArubaFinancialRequest(ArubaFinancialCommunicationTypes.Issued, "f.xml", "<f/>"u8.ToArray(), ArubaUserId: null), default);

        Assert.StartsWith("SDI-1_EC_", answer.EsitoFilename, StringComparison.Ordinal);
        Assert.Equal(ArubaEsitoStatuses.Accepted, (await gateway.GetEsitoStateAsync(answer.MessageId, default)).Status);
        gateway.SetEsitoState(answer.MessageId, new ArubaEsitoState(ArubaEsitoStatuses.Error, "E1", "bad"));
        Assert.Equal("E1", (await gateway.GetEsitoStateAsync(answer.MessageId, default)).ErrorCode);

        var state = await gateway.GetFinancialCommunicationStateAsync(filing.RequestId, default);
        Assert.Equal((ArubaFinancialCommunicationStatuses.Completed, (DateTime?)Now.UtcDateTime), (state.Status, state.ReceiptAt));
        gateway.SetFinancialState(filing.RequestId, state with { Status = ArubaFinancialCommunicationStatuses.Error });
        Assert.Equal(ArubaFinancialCommunicationStatuses.Error, (await gateway.GetFinancialCommunicationStateAsync(filing.RequestId, default)).Status);

        Assert.StartsWith("%PDF", Encoding.UTF8.GetString((await gateway.GetFinancialCommunicationProofAsync(filing.RequestId, default))!), StringComparison.Ordinal);
        gateway.SetFinancialProof(filing.RequestId, "proof"u8.ToArray());
        Assert.Equal("proof"u8.ToArray(), await gateway.GetFinancialCommunicationProofAsync(filing.RequestId, default));

        var unknownMessage = await Assert.ThrowsAsync<UpstreamFailureException>(() => gateway.GetEsitoStateAsync("x", default));
        var unknownRequest = await Assert.ThrowsAsync<UpstreamFailureException>(() => gateway.GetFinancialCommunicationStateAsync("x", default));
        Assert.Equal(("aruba_unknown_reference", "aruba_unknown_reference"), (unknownMessage.Code, unknownRequest.Code));
    }

    [Fact]
    public async Task AnOutage_MakesEveryCallFail()
    {
        var gateway = Gateway();
        gateway.Outage = "down for maintenance";

        var error = await Assert.ThrowsAsync<UpstreamFailureException>(() => gateway.PollDownloadAsync("job", default));

        Assert.Equal(("aruba_unavailable", "down for maintenance"), (error.Code, error.Message));
    }

    [Theory]
    [InlineData(null, "secret", false)]
    [InlineData("user", " ", false)]
    [InlineData("user", "secret", true)]
    public async Task AConnection_NeedsAUserNameAndAPassword(string? username, string? password, bool ok)
    {
        var result = await Gateway().TestConnectionAsync(new ArubaAccount(ArubaEnvironments.Demo, username, password, "IT", null), default);

        Assert.Equal(ok, result.Ok);
    }

    [Fact]
    public async Task TheCompaniesOfAnAccount_AndTheirUsage_AreReported()
    {
        var gateway = Gateway();
        var anonymous = new ArubaAccount(ArubaEnvironments.Demo, null, null, "IT", null);
        var account = new ArubaAccount(ArubaEnvironments.Demo, "user", "secret", "IT", "IT001");
        gateway.PublishMulticedente("user", new ArubaRemoteMulticedente("B", "IT", null, "old", "active", 1, null));
        gateway.PublishMulticedente("user", new ArubaRemoteMulticedente("B", "IT", null, "new", "active", 2, null));
        gateway.PublishMulticedente("user", new ArubaRemoteMulticedente("A", "IT", "IT002", "a", "active", 3, null));
        _ = gateway.PublishReceivedInvoice(Invoice("in.xml", sender: "IT001", receiver: "IT002"));

        Assert.Equal("SIM-MC-OWN", Assert.Single(await gateway.ListMulticedentiAsync(anonymous, default)).Id);
        var companies = await gateway.ListMulticedentiAsync(account, default);
        Assert.Equal(["SIM-MC-IT001", "A", "B"], companies.Select(c => c.Id));
        Assert.Equal("new", companies[2].Description);
        var report = await gateway.GetMulticedentiReportAsync(account, default);
        Assert.Equal([1, 1, 0], report.Usage.Select(u => u.InvoiceCount));
        gateway.ReportPending = true;
        Assert.False((await gateway.GetMulticedentiReportAsync(account, default)).Ready);
    }

    [Fact]
    public async Task InvoiceSearches_FilterByDirectionDatesPartiesStatusAndType()
    {
        var gateway = Gateway();
        var first = gateway.PublishReceivedInvoice(Invoice("first.xml", sender: "IT001", receiver: "IT002"));
        var second = gateway.PublishReceivedInvoice(Invoice("second.p7m", sender: "IT003", receiver: "IT002"));
        _ = await gateway.UploadInvoiceAsync(new ArubaUploadRequest("out.xml.p7m", "<o/>"u8.ToArray()), default);
        var today = DateOnly.FromDateTime(Now.UtcDateTime);
        var all = Search(ArubaDirections.In);

        Assert.True(second.IsSigned);
        Assert.False(first.IsSigned);
        var page = await gateway.FindInvoicesAsync(all with { Page = 2, Size = 1 }, default);
        Assert.Equal((2, 2, second.Id), (page.TotalElements, page.TotalPages, Assert.Single(page.Content).Id));
        Assert.Single((await gateway.FindInvoicesAsync(all with { SenderVatCode = "it001" }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { SenderFiscalCode = "nobody" }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { ReceiverVatCode = "IT009" }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { ReceiverFiscalCode = "nobody" }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { Status = ArubaInvoiceStatuses.Sent }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { DocumentType = "TD99" }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { CreationStartDate = today.AddDays(1) }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { CreationEndDate = today.AddDays(-1) }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { ModifiedStartDate = today.AddDays(1) }, default)).Content);
        Assert.Empty((await gateway.FindInvoicesAsync(all with { ModifiedEndDate = today.AddDays(-1) }, default)).Content);
        Assert.Equal(2, (await gateway.FindInvoicesAsync(all with { CreationStartDate = today, CreationEndDate = today }, default)).TotalElements);
        Assert.Single((await gateway.FindInvoicesAsync(Search(ArubaDirections.Out), default)).Content);
    }

    [Fact]
    public async Task Notifications_AdvanceTheStateOfSentInvoicesOnly()
    {
        var gateway = Gateway();
        var sent = await gateway.UploadInvoiceAsync(new ArubaUploadRequest("out.xml", "<o/>"u8.ToArray()), default);
        var at = Now.UtcDateTime.AddHours(1);

        gateway.PublishNotification(ArubaDirections.Out, sent.ArubaId, Notification("n2.xml", ArubaNotificationTypes.Delivery, at));
        gateway.PublishNotification(ArubaDirections.Out, sent.ArubaId, Notification("n2.xml", ArubaNotificationTypes.Delivery, at));
        gateway.PublishNotification(ArubaDirections.Out, sent.ArubaId, Notification("n1.xml", ArubaNotificationTypes.Outcome, at));
        gateway.PublishNotification(ArubaDirections.In, sent.ArubaId, Notification("n3.xml", ArubaNotificationTypes.Rejection, at));
        gateway.PublishNotification(ArubaDirections.Out, "unknown", Notification("n4.xml", ArubaNotificationTypes.Rejection, at));

        Assert.Equal(ArubaInvoiceStatuses.Delivered, (await gateway.GetInvoiceStateAsync(sent.ArubaId, ArubaDirections.Out, default))?.Status);
        Assert.Equal(ArubaInvoiceStatuses.Delivered, Assert.Single((await gateway.FindInvoicesAsync(Search(ArubaDirections.Out), default)).Content).Status);
        Assert.Equal(["n1.xml", "n2.xml"], (await gateway.ListNotificationsAsync(sent.ArubaId, ArubaDirections.Out, default)).Select(n => n.Filename));
        Assert.Empty(await gateway.ListNotificationsAsync("nothing", ArubaDirections.Out, default));
        Assert.NotNull(await gateway.GetNotificationAsync(ArubaDirections.Out, "n2.xml", default));
        Assert.Null(await gateway.GetNotificationAsync(ArubaDirections.Out, "n3.xml", default));
        Assert.Null(await gateway.GetInvoiceStateAsync("nothing", ArubaDirections.Out, default));

        // A state without a catalog entry is advanced alone.
        var state = new ArubaInvoiceState(ArubaInvoiceStatuses.Sent, null, null, "SDI-9", PddAvailable: false, [], Now.UtcDateTime);
        gateway.SetInvoiceState(ArubaDirections.Out, "bare", state);
        gateway.PublishNotification(ArubaDirections.Out, "bare", Notification("n5.xml", ArubaNotificationTypes.Rejection, at));
        Assert.Equal(ArubaInvoiceStatuses.Rejected, (await gateway.GetInvoiceStateAsync("bare", ArubaDirections.Out, default))?.Status);
    }

    private static InProcessArubaGateway Gateway() => new(new FixedTimeProvider(Now));

    private static string Read(ZipArchiveEntry entry)
    {
        using var reader = new StreamReader(entry.Open());
        return reader.ReadToEnd();
    }

    private static ArubaSimulatedInvoice Invoice(string filename, string sender, string receiver) => new(
        filename,
        "SDI-" + filename,
        "<i/>"u8.ToArray(),
        new ArubaPartyDto("Sender", sender, "SF"),
        new ArubaPartyDto("Receiver", receiver, "RF"),
        "7",
        new DateOnly(2026, 5, 1),
        10m);

    private static ArubaInvoiceSearch Search(string direction) =>
        new(direction, null, null, null, null, null, null, null, null, null, null, null, null, null, null);

    private static ArubaNotificationFile Notification(string filename, string type, DateTime at) =>
        new(filename, type, "out.xml", "SDI-1", null, null, at, null);
}
