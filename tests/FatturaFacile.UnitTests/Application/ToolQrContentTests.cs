// <copyright file="ToolQrContentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.QrGenerator;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The content of the QR code generator.</summary>
public sealed class ToolQrContentTests
{
    private const string Iban = "CH93 0076 2011 6238 5295 7";

    /// <summary>Web addresses get a scheme unless they have one.</summary>
    /// <param name="entered">The address.</param>
    /// <param name="payload">The content.</param>
    [Theory]
    [InlineData(" example.ch/a ", "https://example.ch/a")]
    [InlineData("example.ch:8080", "https://example.ch:8080")]
    [InlineData("http://example.ch", "http://example.ch")]
    [InlineData("MAILTO:a@example.ch", "MAILTO:a@example.ch")]
    public void Web(string entered, string payload) =>
        Assert.Equal(payload, Build(new QrContentInput { Kind = QrContentKinds.Web, WebAddress = entered }).Payload);

    /// <summary>A network escapes its separators and omits the password when it is open.</summary>
    [Fact]
    public void Wifi()
    {
        var secured = Build(new QrContentInput { Kind = QrContentKinds.Wifi, Ssid = "Caf\u00E9;1", Password = "a:b\\c,\"d", Hidden = true });
        var open = Build(new QrContentInput { Kind = QrContentKinds.Wifi, Ssid = "Guest", Security = "nopass", Password = "ignored" });

        Assert.Equal("WIFI:T:WPA;S:Caf\u00E9\\;1;P:a\\:b\\\\c\\,\\\"d;H:true;;", secured.Payload);
        Assert.Equal("WIFI:T:nopass;S:Guest;;", open.Payload);
    }

    /// <summary>E-mail, phone, SMS and plain text.</summary>
    [Fact]
    public void Messages()
    {
        var mail = Build(new QrContentInput { Kind = QrContentKinds.Email, Recipient = "a+b@example.ch", Subject = "Hi & bye", Text = "1\n2" });
        var bare = Build(new QrContentInput { Kind = QrContentKinds.Email, Recipient = "a@example.ch" });
        var call = Build(new QrContentInput { Kind = QrContentKinds.Phone, Phone = "+41 (91) 000-00-00" });
        var sms = Build(new QrContentInput { Kind = QrContentKinds.Sms, Phone = "091 000", Text = "Hi" });
        var text = Build(new QrContentInput { Kind = QrContentKinds.Text, Text = "a\r\nb" });

        Assert.Equal("mailto:a%2Bb@example.ch?subject=Hi%20%26%20bye&body=1%0D%0A2", mail.Payload);
        Assert.Equal("mailto:a@example.ch", bare.Payload);
        Assert.Equal("tel:+41910000000", call.Payload);
        Assert.Equal("SMSTO:091000:Hi", sms.Payload);
        Assert.Equal("a\nb", text.Payload);
    }

    /// <summary>The SEPA transfer code follows EPC069-12 and drops empty trailing lines.</summary>
    [Fact]
    public void Transfer()
    {
        var full = Build(new QrContentInput { Kind = QrContentKinds.Epc, Name = "Test SA", Iban = Iban, Bic = "postchbe", Amount = 12.5m, Remittance = "Invoice 1" });
        var open = Build(new QrContentInput { Kind = QrContentKinds.Epc, Name = "Test SA", Iban = Iban });

        Assert.Equal("BCD\n002\n1\nSCT\nPOSTCHBE\nTest SA\nCH9300762011623852957\nEUR12.50\n\n\nInvoice 1", full.Payload);
        Assert.Equal("BCD\n002\n1\nSCT\n\nTest SA\nCH9300762011623852957", open.Payload);
    }

    /// <summary>What is missing or wrong is named and leaves no content.</summary>
    [Fact]
    public void Issues()
    {
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Web }, QrContentIssues.Empty);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Web, WebAddress = "a b" }, QrContentIssues.AddressInvalid);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Text, Text = " " }, QrContentIssues.Empty);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Wifi }, QrContentIssues.SsidMissing, QrContentIssues.PasswordMissing);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Email }, QrContentIssues.Empty);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Email, Recipient = "a" }, QrContentIssues.EmailInvalid);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Phone }, QrContentIssues.Empty);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Sms, Phone = "abc" }, QrContentIssues.PhoneInvalid);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Epc }, QrContentIssues.Empty);
        AssertIssues(
            new QrContentInput { Kind = QrContentKinds.Epc, Iban = "CH00", Bic = "1", Amount = 0.001m },
            QrContentIssues.NameMissing,
            QrContentIssues.IbanInvalid,
            QrContentIssues.BicInvalid,
            QrContentIssues.AmountInvalid);
        AssertIssues(new QrContentInput { Kind = QrContentKinds.Epc, Name = new string('\u00E9', 150), Iban = Iban, Remittance = "x" }, QrContentIssues.TooLong);
    }

    /// <summary>The query refuses unknown kinds and security modes and over-long fields.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Query()
    {
        var validator = new CalculateQrContentQueryValidator();
        var handler = new CalculateQrContentQueryHandler();
        var input = new QrContentInput { Kind = QrContentKinds.Text, Text = "x" };

        var answer = await handler.Handle(new CalculateQrContentQuery(input), CancellationToken.None);

        Assert.Equal("x", answer.Payload);
        Assert.True((await validator.ValidateAsync(new CalculateQrContentQuery(input))).IsValid);
        Assert.False((await validator.ValidateAsync(new CalculateQrContentQuery(new QrContentInput { Kind = "other" }))).IsValid);
        Assert.False((await validator.ValidateAsync(new CalculateQrContentQuery(new QrContentInput { Kind = QrContentKinds.Wifi, Security = "WPA9" }))).IsValid);
        Assert.False((await validator.ValidateAsync(new CalculateQrContentQuery(new QrContentInput { Kind = QrContentKinds.Text, Text = new string('a', 3001) }))).IsValid);
    }

    private static QrContentDto Build(QrContentInput input) => QrContentBuilder.Build(input);

    private static void AssertIssues(QrContentInput input, params string[] issues)
    {
        var answer = Build(input);

        Assert.Null(answer.Payload);
        Assert.Equal(issues, answer.Issues);
    }
}
