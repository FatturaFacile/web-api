// <copyright file="ReportLinkTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Web;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Reports.Tracking;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.Reports;

/// <summary>
/// The signed links of the report mails and the pages the click tracking may lead to.
/// </summary>
public sealed class ReportLinkTests
{
    private const string Path = "/api/v1/reports/track/click/6f1b8c64-5c8e-4f4c-9f3c-1d3a0a1c2b3d";

    private readonly Mock<IDateTimeProvider> _clock = new();

    public ReportLinkTests()
    {
        _ = _clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void ASignedLink_IsValid_AndAnyChangeBreaksIt()
    {
        var signer = NewSigner("secret-key");
        var link = signer.Sign(Path, new Dictionary<string, string> { ["target"] = "/crm" });

        Assert.True(signer.IsValid(Path, Query(link)));
        Assert.False(signer.IsValid(Path + "x", Query(link)));
        Assert.False(signer.IsValid(Path, Query(link).Select(p => string.Equals(p.Key, "target", StringComparison.Ordinal) ? new KeyValuePair<string, string>("target", "/inventory") : p)));
        Assert.False(signer.IsValid(Path, Query(link).Where(p => !string.Equals(p.Key, ReportLinkSigner.SignatureParameter, StringComparison.Ordinal))));
        Assert.False(NewSigner("another-key").IsValid(Path, Query(link)));
    }

    [Fact]
    public void ALinkWithoutAQuery_CanBeSigned()
    {
        var signer = NewSigner("secret-key");

        var link = signer.Sign(Path);

        Assert.True(signer.IsValid(Path, Query(link)));
    }

    [Fact]
    public void AnExpiringLink_StopsWorkingAfterItsExpiry()
    {
        var signer = NewSigner("secret-key");
        var link = signer.Sign(Path, query: null, expiresAt: new DateTime(2026, 3, 1, 12, 30, 0, DateTimeKind.Utc));

        Assert.True(signer.IsValid(Path, Query(link)));
        _ = _clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 3, 1, 12, 30, 1, DateTimeKind.Utc));
        Assert.False(signer.IsValid(Path, Query(link)));
    }

    [Fact]
    public void AnExpiryThatIsNotANumber_IsRejected()
    {
        var signer = NewSigner("secret-key");
        var link = signer.Sign(Path, new Dictionary<string, string> { [ReportLinkSigner.ExpiresParameter] = "soon" });

        Assert.False(signer.IsValid(Path, Query(link)));
    }

    [Fact]
    public void WithoutAConfiguredKey_TheProcessKeyStillSignsAndVerifies()
    {
        var signer = NewSigner(null);
        var link = signer.Sign(Path);

        Assert.True(signer.IsValid(Path, Query(link)));
        Assert.False(NewSigner("configured").IsValid(Path, Query(link)));
    }

    [Fact]
    public void TheSignerRejectsNulls()
    {
        var signer = NewSigner("k");

        _ = Assert.Throws<ArgumentException>(() => signer.Sign(" "));
        _ = Assert.Throws<ArgumentNullException>(() => signer.IsValid(null!, []));
        _ = Assert.Throws<ArgumentNullException>(() => signer.IsValid(Path, null!));
    }

    [Theory]
    [InlineData(null, "/dashboard")]
    [InlineData("", "/dashboard")]
    [InlineData("  ", "/dashboard")]
    [InlineData("https://evil.test/dashboard", "/dashboard")]
    [InlineData("http://evil.test", "/dashboard")]
    [InlineData("//evil.test/crm", "/dashboard")]
    [InlineData("/admin", "/dashboard")]
    [InlineData("/crmother", "/dashboard")]
    [InlineData("/crm", "/crm")]
    [InlineData("/crm/contacts/12", "/crm/contacts/12")]
    [InlineData(" /sales/invoices ", "/sales/invoices")]
    [InlineData("/settings/notifications", "/settings/notifications")]
    [InlineData("/inventory/stock", "/inventory/stock")]
    [InlineData("/field-service", "/field-service")]
    [InlineData("/appointments/9", "/appointments/9")]
    public void TheClickTarget_IsReducedToAnAllowedPath(string? target, string expected)
        => Assert.Equal(expected, ReportClickTargets.Sanitize(target));

    private static IEnumerable<KeyValuePair<string, string>> Query(string link)
    {
        var collection = HttpUtility.ParseQueryString(link[(link.IndexOf('?', StringComparison.Ordinal) + 1)..]);
        return collection.AllKeys.Select(key => new KeyValuePair<string, string>(key!, collection[key]!)).ToList();
    }

    private ReportLinkSigner NewSigner(string? key) =>
        new(Options.Create(new ReportLinkOptions { SigningKey = key }), _clock.Object);
}
