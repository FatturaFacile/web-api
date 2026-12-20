// <copyright file="ArubaEInvoicingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The vocabularies, the search filter and the errors of the Aruba e-invoicing module.</summary>
public sealed class ArubaEInvoicingRulesTests
{
    /// <summary>Only an invoice that is still moving through the SDI is not final.</summary>
    /// <param name="status">The status.</param>
    /// <param name="expected">Whether it is final.</param>
    [Theory]
    [InlineData("processing", false)]
    [InlineData("sent", false)]
    [InlineData("delivered", false)]
    [InlineData("processing_error", true)]
    [InlineData("rejected", true)]
    [InlineData("not_delivered", true)]
    [InlineData("undeliverable_address", true)]
    [InlineData("accepted", true)]
    [InlineData("refused", true)]
    [InlineData("deadline_expired", true)]
    [InlineData("received", true)]
    public void InvoiceStatuses_KnowWhichAreFinal(string status, bool expected)
    {
        Assert.Equal(expected, ArubaInvoiceStatuses.IsFinal(status));
        Assert.Contains(status, ArubaInvoiceStatuses.All);
    }

    /// <summary>An answer or a communication is settled once it left the submitted state.</summary>
    [Fact]
    public void EsitoAndCommunicationStatuses_KnowWhichAreFinal()
    {
        Assert.False(ArubaEsitoStatuses.IsFinal(ArubaEsitoStatuses.Submitted));
        Assert.True(ArubaEsitoStatuses.IsFinal(ArubaEsitoStatuses.Accepted));
        Assert.True(ArubaEsitoStatuses.IsFinal(ArubaEsitoStatuses.Error));
        Assert.False(ArubaFinancialCommunicationStatuses.IsFinal(ArubaFinancialCommunicationStatuses.Pending));
        Assert.False(ArubaFinancialCommunicationStatuses.IsFinal(ArubaFinancialCommunicationStatuses.Submitted));
        Assert.True(ArubaFinancialCommunicationStatuses.IsFinal(ArubaFinancialCommunicationStatuses.Completed));
        Assert.True(ArubaFinancialCommunicationStatuses.IsFinal(ArubaFinancialCommunicationStatuses.Error));
    }

    /// <summary>The lists of codes hold what the routes accept.</summary>
    [Fact]
    public void Vocabularies_ListTheirCodes()
    {
        Assert.Equal(["out", "in"], ArubaDirections.All);
        Assert.Equal(["xml", "zip", "pdd", "preview"], ArubaDownloadTypes.All);
        Assert.Equal(["EC01", "EC02"], ArubaEsitoCodes.All);
        Assert.Equal(["DTE", "DTR", "ANN"], ArubaFinancialCommunicationTypes.All);
        Assert.Equal("sync", ArubaTransmissionSources.Sync);
        Assert.Equal("upload", ArubaTransmissionSources.Upload);
        Assert.Equal("webhook", ArubaTransmissionSources.Webhook);
        Assert.Equal("simulator", ArubaTransmissionSources.Simulator);
        Assert.Equal("failed", ArubaDownloadStatuses.Failed);
    }

    /// <summary>The states of a job are built by the three factories.</summary>
    [Fact]
    public void DownloadPoll_BuildsTheThreeStates()
    {
        var done = ArubaDownloadPoll.Done(new byte[] { 1 });

        Assert.Equal("requested", ArubaDownloadPoll.Working.Status);
        Assert.Equal("ready", done.Status);
        Assert.Equal(1, done.Content!.Value.Length);
        Assert.Equal("failed", ArubaDownloadPoll.Broken("boom").Status);
        Assert.Equal("boom", ArubaDownloadPoll.Broken("boom").Error);
    }

    /// <summary>The search finds the text in any case in the file name, the SDI identifier, the number and the parties.</summary>
    [Fact]
    public void Search_FindsTheTextInEverySearchableColumn()
    {
        var filter = ArubaListings.Search("ACME").Compile();

        Assert.True(filter(new ArubaTransmission { Filename = "acme.xml" }));
        Assert.True(filter(new ArubaTransmission { Filename = "x", SdiId = "sdi-acme" }));
        Assert.True(filter(new ArubaTransmission { Filename = "x", InvoiceNumber = "Acme/1" }));
        Assert.True(filter(new ArubaTransmission { Filename = "x", SenderDescription = "The ACME Srl" }));
        Assert.True(filter(new ArubaTransmission { Filename = "x", ReceiverDescription = "acme" }));
        Assert.False(filter(new ArubaTransmission { Filename = "x" }));
        Assert.Throws<ArgumentNullException>(() => ArubaListings.Search(null!));
    }

    /// <summary>Every error carries its code.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("aruba_transmission_not_found", ArubaErrors.TransmissionNotFound().Code);
        Assert.Equal("aruba_download_not_found", ArubaErrors.DownloadNotFound().Code);
        Assert.Equal("aruba_esito_not_found", ArubaErrors.EsitoNotFound().Code);
        Assert.Equal("aruba_financial_communication_not_found", ArubaErrors.FinancialCommunicationNotFound().Code);
        Assert.Equal("aruba_file_not_found", ArubaErrors.FileNotFound().Code);
        Assert.Equal("aruba_pdd_not_available", ArubaErrors.ProofNotAvailable().Code);
        Assert.Equal("aruba_document_unavailable", ArubaErrors.DocumentUnavailable().Code);
        Assert.Equal("aruba_esito_not_sendable", ArubaErrors.EsitoNotSendable().Code);
        Assert.Equal("aruba_esito_already_sent", ArubaErrors.EsitoAlreadySent().Code);
        Assert.True(ArubaErrors.InvalidDownloadInvoices().Errors.ContainsKey("ids"));
        Assert.IsType<EntityNotFoundException>(ArubaErrors.FileNotFound());
    }
}
