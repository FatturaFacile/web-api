// <copyright file="InProcessArubaGatewayAccountTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.Aruba;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The sign-in, the companies of the account and their usage report, in the in-process Aruba service.</summary>
public sealed class InProcessArubaGatewayAccountTests
{
    private static readonly DateTimeOffset Start = new(2026, 3, 1, 8, 0, 0, TimeSpan.Zero);
    private readonly InProcessArubaGateway _gateway = new(new FixedTimeProvider(Start));

    /// <summary>Credentials are accepted when both are there, with tokens that expire, and refused otherwise.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TestConnection_AcceptsCompleteCredentialsOnly()
    {
        var accepted = await _gateway.TestConnectionAsync(new ArubaAccount("demo", "user", "pw", "IT", "01234567890"), CancellationToken.None);
        var noPassword = await _gateway.TestConnectionAsync(new ArubaAccount("demo", "user", " ", "IT", VatCode: null), CancellationToken.None);
        var noUser = await _gateway.TestConnectionAsync(new ArubaAccount("demo", Username: null, "pw", "IT", VatCode: null), CancellationToken.None);

        Assert.True(accepted.Ok);
        Assert.Null(accepted.Error);
        Assert.StartsWith("SIM-AT-", accepted.AccessToken, StringComparison.Ordinal);
        Assert.StartsWith("SIM-RT-", accepted.RefreshToken, StringComparison.Ordinal);
        Assert.Equal(Start.UtcDateTime.AddMinutes(30), accepted.AccessTokenExpiresAt);
        Assert.Equal(Start.UtcDateTime.AddHours(6), accepted.RefreshTokenExpiresAt);
        Assert.Equal("user", accepted.UserInfo["username"]);
        Assert.Equal("demo", accepted.UserInfo["environment"]);
        Assert.Equal(2048, accepted.UsedSpaceKb);
        Assert.Equal(1_048_576, accepted.MaxSpaceKb);
        Assert.False(noPassword.Ok);
        Assert.Null(noPassword.AccessToken);
        Assert.Empty(noPassword.UserInfo);
        Assert.False(noUser.Ok);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.TestConnectionAsync(null!, CancellationToken.None));
    }

    /// <summary>The account lists its own company and the ones published for its user, in a stable order, and a replaced company is listed once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ListMulticedenti_ListsTheOwnCompanyAndThePublishedOnes()
    {
        var account = new ArubaAccount("demo", "lister", "pw", "IT", "01234567890");
        _gateway.PublishMulticedente("lister", new ArubaRemoteMulticedente("MC-B", "IT", "222", "B", "active", 5, CreatedAt: null));
        _gateway.PublishMulticedente("lister", new ArubaRemoteMulticedente("MC-A", "IT", "111", "A", "active", 5, CreatedAt: null));
        _gateway.PublishMulticedente("lister", new ArubaRemoteMulticedente("MC-A", "IT", "111", "A2", "active", 6, CreatedAt: null));

        var companies = await _gateway.ListMulticedentiAsync(account, CancellationToken.None);
        var alone = await _gateway.ListMulticedentiAsync(new ArubaAccount("demo", Username: null, Password: null, CountryCode: null, VatCode: null), CancellationToken.None);

        Assert.Equal(new[] { "SIM-MC-01234567890", "MC-A", "MC-B" }, companies.Select(c => c.Id));
        Assert.Equal("A2", companies[1].Description);
        Assert.Equal("Simulated company", companies[0].Description);
        Assert.Equal("SIM-MC-OWN", Assert.Single(alone).Id);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.ListMulticedentiAsync(null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => _gateway.PublishMulticedente(null!, new ArubaRemoteMulticedente("x", CountryCode: null, VatCode: null, Description: null, Status: null, UsedSpaceKb: null, CreatedAt: null)));
        Assert.Throws<ArgumentNullException>(() => _gateway.PublishMulticedente("x", null!));
    }

    /// <summary>The report counts the invoices of each company, is not ready on demand, and fails like every call during an outage.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Report_CountsTheInvoicesOfEachCompany()
    {
        var account = new ArubaAccount("demo", "reporter", "pw", "IT", "01234567890");
        var empty = new ArubaPartyDto(Description: null, VatCode: null, FiscalCode: null);
        _ = _gateway.PublishReceivedInvoice(new ArubaSimulatedInvoice("a.xml", "S1", "<a/>"u8.ToArray(), new ArubaPartyDto("Supplier", "999", FiscalCode: null), new ArubaPartyDto(Description: null, "01234567890", FiscalCode: null), "1", new DateOnly(2026, 3, 1), 1m));
        _ = _gateway.PublishReceivedInvoice(new ArubaSimulatedInvoice("b.xml", "S2", "<b/>"u8.ToArray(), empty, empty, "2", new DateOnly(2026, 3, 1), 1m));
        _gateway.PublishMulticedente("reporter", new ArubaRemoteMulticedente("MC-NOVAT", "IT", VatCode: null, "No VAT", "active", UsedSpaceKb: null, CreatedAt: null));

        var report = await _gateway.GetMulticedentiReportAsync(account, CancellationToken.None);
        _gateway.ReportPending = true;
        var pending = await _gateway.GetMulticedentiReportAsync(account, CancellationToken.None);
        _gateway.ReportPending = false;
        _gateway.Outage = "down";

        Assert.True(report.Ready);
        Assert.Equal(1, report.Usage.Single(u => string.Equals(u.ArubaId, "SIM-MC-01234567890", StringComparison.Ordinal)).InvoiceCount);
        Assert.Equal(0, report.Usage.Single(u => string.Equals(u.ArubaId, "MC-NOVAT", StringComparison.Ordinal)).InvoiceCount);
        Assert.Null(report.Usage.Single(u => string.Equals(u.ArubaId, "MC-NOVAT", StringComparison.Ordinal)).UsedSpaceKb);
        Assert.False(pending.Ready);
        Assert.Empty(pending.Usage);
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.GetMulticedentiReportAsync(account, CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.TestConnectionAsync(account, CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.ListMulticedentiAsync(account, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.GetMulticedentiReportAsync(null!, CancellationToken.None));
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
