// <copyright file="SdiInfrastructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using FatturaFacile.Application.Sdi.Connection;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.Infrastructure.Sdi;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Sdi;

public sealed class SdiInfrastructureTests
{
    private const string Xml = "<FatturaElettronica versione=\"FPR12\"/>";

    [Fact]
    public void P7mReader_ReturnsPlainXmlAsItIs()
    {
        var opened = new CmsP7mReader().Open(Encoding.UTF8.GetBytes(Xml));

        Assert.Equal(Xml, opened.Xml);
        Assert.Null(opened.SignatureVerified);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void P7mReader_OpensAndVerifiesASignedEnvelope(bool base64)
    {
        var signed = Sign(Xml);
        var content = base64 ? Encoding.ASCII.GetBytes(Convert.ToBase64String(signed)) : signed;

        var opened = new CmsP7mReader().Open(content);

        Assert.Equal(Xml, opened.Xml);
        Assert.True(opened.SignatureVerified);
    }

    [Theory]
    [InlineData("<Other/>")]
    [InlineData("neither xml nor an envelope")]
    [InlineData("AAAA")]
    public void P7mReader_RefusesWhatIsNotAFatturaPaFile(string content) =>
        Assert.Throws<BusinessRuleViolationException>(() => new CmsP7mReader().Open(Encoding.UTF8.GetBytes(content)));

    [Fact]
    public async Task Gateway_HandlesTheOfflineChannelsAndRefusesTheOthers()
    {
        var gateway = new ChannelSdiGateway(Options.Create(new SdiOptions()));
        var tenant = new Tenant("Acme", "Acme SA");

        var none = await gateway.SendAsync(tenant, "IT1_00001.xml", Xml, CancellationToken.None);
        tenant.ChooseSdiChannel(SdiChannels.Manual);
        var manual = await gateway.SendAsync(tenant, "IT1_00001.xml.p7m", Xml, CancellationToken.None);
        tenant.ChooseSdiChannel(SdiChannels.Local);
        var local = await gateway.SendAsync(tenant, "IT1_00001.xml", Xml, CancellationToken.None);
        var invalid = await gateway.SendAsync(tenant, "IT1_00001.xml", "<Other/>", CancellationToken.None);
        tenant.ChooseSdiChannel(SdiChannels.Pec);
        var pec = await gateway.SendAsync(tenant, "IT1_00001.xml", Xml, CancellationToken.None);

        Assert.False(none.Accepted);
        Assert.Equal("IT1_00001", manual.Identifier);
        Assert.True(local.Accepted);
        Assert.False(invalid.Accepted);
        Assert.False(pec.Accepted);
    }

    [Fact]
    public void Gateway_FallsBackToTheChannelOfTheInstallation()
    {
        var gateway = new ChannelSdiGateway(Options.Create(new SdiOptions { DefaultChannel = SdiChannels.Manual }));

        Assert.Equal(SdiChannels.Manual, gateway.ChannelFor(new Tenant("Acme", "Acme SA")));
    }

    [Fact]
    public async Task FileStore_KeepsFilesInsideItsDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-sdi", Guid.NewGuid().ToString("N"));
        var store = new FileSystemSdiFileStore(Options.Create(new SdiStorageOptions { Directory = directory }));

        await store.SaveAsync("sdi/a/b.xml", Xml, CancellationToken.None);

        Assert.Equal(Xml, await store.ReadAsync("sdi/a/b.xml", CancellationToken.None));
        Assert.Null(await store.ReadAsync("sdi/a/missing.xml", CancellationToken.None));
        await Assert.ThrowsAsync<InvalidOperationException>(() => store.SaveAsync("../outside.xml", Xml, CancellationToken.None));
    }

    [Fact]
    public async Task Smtp_LogsInAfterStartTls()
    {
        await using var plain = new ScriptedStream("220 hello", "250-first", "250 ok", "220 go");
        await using var secured = new ScriptedStream("250 ok", "334 user", "334 password", "235 accepted");

        var accepted = await PecProtocol.SmtpLoginAsync(new PecChannel(plain, secured), "user", "secret", CancellationToken.None);

        Assert.True(accepted);
        Assert.Contains("STARTTLS", plain.Sent, StringComparison.Ordinal);
        Assert.Contains("AUTH LOGIN", secured.Sent, StringComparison.Ordinal);
        Assert.Contains(Convert.ToBase64String(Encoding.UTF8.GetBytes("secret")), secured.Sent, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("554 no")]
    [InlineData("220 hello|250 ok|334 user|334 password|535 refused")]
    [InlineData("220 hello")]
    public async Task Smtp_ReportsARefusal(string script)
    {
        await using var stream = new ScriptedStream(script.Split('|'));

        Assert.False(await PecProtocol.SmtpLoginAsync(new PecChannel(stream), "user", "secret", CancellationToken.None));
    }

    [Fact]
    public async Task Imap_OpensTheInbox_AndQuotesTheLogin()
    {
        await using var plain = new ScriptedStream("* OK ready", "a0 OK begin");
        await using var secured = new ScriptedStream("a1 OK logged in", "* 3 EXISTS", "a2 OK selected");

        var opened = await PecProtocol.ImapOpenInboxAsync(new PecChannel(plain, secured), "user", "pa\"ss", CancellationToken.None);

        Assert.True(opened);
        Assert.Contains("a1 LOGIN \"user\" \"pa\\\"ss\"", secured.Sent, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("* BYE")]
    [InlineData("* OK ready|a1 NO refused")]
    [InlineData("* OK ready|a1 OK in")]
    public async Task Imap_ReportsARefusal(string script)
    {
        await using var stream = new ScriptedStream(script.Split('|'));

        Assert.False(await PecProtocol.ImapOpenInboxAsync(new PecChannel(stream), "user", "secret", CancellationToken.None));
    }

    [Theory]
    [InlineData("localhost", 465, "user")]
    [InlineData("127.0.0.1", 22, "user")]
    [InlineData("127.0.0.1", 465, "user\r\nQUIT")]
    public async Task Probe_RefusesPrivateHostsOtherPortsAndInjectedCommands(string host, int port, string username)
    {
        var probe = new PecMailboxProbe(Options.Create(new SdiOptions()));

        Assert.False(await probe.CanSendAsync(new PecEndpoint(host, port, username, "secret"), CancellationToken.None));
        Assert.False(await probe.CanReceiveAsync(new PecEndpoint(host, port, username, "secret"), CancellationToken.None));
    }

    private static byte[] Sign(string xml)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=Signer", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
        var cms = new SignedCms(new ContentInfo(Encoding.UTF8.GetBytes(xml)));
        cms.ComputeSignature(new CmsSigner(certificate) { IncludeOption = X509IncludeOption.EndCertOnly });
        return cms.Encode();
    }
}
