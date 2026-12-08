// <copyright file="SdiEntityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.UnitTests.Domain.Sdi;

public sealed class SdiEntityTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(FpaStatuses.Draft, FpaStatuses.Validated, true)]
    [InlineData(FpaStatuses.Transmitted, FpaStatuses.Delivered, true)]
    [InlineData(FpaStatuses.Delivered, FpaStatuses.Rejected, false)]
    [InlineData(FpaStatuses.Rejected, FpaStatuses.Delivered, false)]
    public void CanTransition_FollowsTheLifecycle(string from, string to, bool expected) =>
        Assert.Equal(expected, FpaStatuses.CanTransition(from, to));

    [Fact]
    public void Reject_SetsTheWindowOnce_AndOnlyFromATransmittedEnvelope()
    {
        var draft = Document();
        draft.Reject(Now, Now.AddDays(5), "[]");
        var sent = Document();
        sent.Record(FpaStatuses.Transmitted, null);
        sent.Reject(Now, Now.AddDays(5), "[1]");
        sent.Reject(Now.AddDays(1), Now.AddDays(6), "[2]");

        Assert.Equal(FpaStatuses.Draft, draft.Status);
        Assert.Null(draft.RejectedAt);
        Assert.Equal(FpaStatuses.Rejected, sent.Status);
        Assert.Equal(Now, sent.RejectedAt);
        Assert.Equal(Now.AddDays(5), sent.ResubmissionDeadlineAt);
        Assert.Equal("[1]", sent.ValidationErrors);
    }

    [Fact]
    public void TryTransition_AcceptsTheCurrentStatus_AndDescribeCutsALongNumber()
    {
        var document = Document();
        document.Describe("FPR12", "TD01", new string('9', FpaDocument.NumberMaxLength + 5), new DateOnly(2026, 3, 1));

        Assert.True(document.TryTransition(FpaStatuses.Draft));
        Assert.False(document.TryTransition(FpaStatuses.Delivered));
        Assert.Equal(FpaDocument.NumberMaxLength, document.DocumentNumber!.Length);
    }

    [Fact]
    public void Metadata_IsBeingSent_OnlyWhileAFreshClaimHasNoIdentifier()
    {
        var state = new SdiInvoiceMetadata(Guid.CreateVersion7());
        state.Claim("FPR12", "IT1_00001.xml", Now);

        Assert.True(state.IsBeingSent(Now.AddMinutes(15)));
        Assert.False(state.IsBeingSent(Now.AddMinutes(16)));

        state.RecordSent("SDI-1", "<x/>", Now);
        Assert.False(state.IsBeingSent(Now));
        Assert.Equal("SDI-1", state.SdiIdentifier);

        state.RecordFailure("<y/>");
        Assert.Equal(SdiInvoiceStatuses.Failed, state.SdiStatus);
        state.MarkRejected();
        Assert.Equal(SdiInvoiceStatuses.Rejected, state.SdiStatus);
        state.RecordGenerated("FPA12", "IT1_00002.xml", "<z/>");
        Assert.Equal(SdiInvoiceStatuses.Generated, state.SdiStatus);
        Assert.Equal("FPA12", state.TransmissionFormat);
    }

    [Fact]
    public void OutboundLog_CutsALongError()
    {
        var log = new SdiOutboundLog(null, "manual", SdiOutboundLog.Failed);
        log.SetDetails("a.xml", null, null, new string('e', SdiOutboundLog.ErrorMaxLength + 1));

        Assert.Equal(SdiOutboundLog.ErrorMaxLength, log.Error!.Length);
        Assert.Equal(SdiOutboundLog.SendAction, log.Action);
    }

    [Fact]
    public void Configuration_NormalizesTheTransmitter()
    {
        var configuration = new SdiConfiguration();
        configuration.SetTransmitter(" ch ", " CODE ");
        Assert.Equal("CH", configuration.TransmitterCountryCode);
        Assert.Equal("CODE", configuration.TransmitterFiscalCode);

        configuration.SetTransmitter(" ", null);
        Assert.Equal(SdiConfiguration.DefaultCountry, configuration.TransmitterCountryCode);
        Assert.Null(configuration.TransmitterFiscalCode);
        Assert.Equal(SdiConfiguration.DefaultRecipientCode, configuration.DefaultCodiceDestinatario);
    }

    [Fact]
    public void Tenant_KeepsTheChannelAndTheMailbox()
    {
        var tenant = new Tenant("Acme", "Acme SA");
        tenant.ChooseSdiChannel(SdiChannels.Manual);
        tenant.ConfigureSdiPecServers("smtp.test", 465, "imap.test", 993);
        tenant.SetSdiPecLogin("user", "secret");
        tenant.RecordSdiPecState("sdi01@pec.fatturapa.it", Now);

        Assert.Equal(SdiChannels.Manual, tenant.SdiChannel);
        Assert.Equal("smtp.test", tenant.SdiPecSmtpHost);
        Assert.Equal(993, tenant.SdiPecImapPort);
        Assert.Equal("user", tenant.SdiPecUsername);
        Assert.Equal("secret", tenant.SdiPecPassword);
        Assert.Equal(Now, tenant.SdiPecFirstSentAt);
        Assert.Equal(0, tenant.SdiFileCounter);
    }

    private static FpaDocument Document() => new(FpaDirections.Outbound, "FPR12", "TD01");
}
