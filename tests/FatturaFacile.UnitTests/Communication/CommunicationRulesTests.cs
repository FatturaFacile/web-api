// <copyright file="CommunicationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Communication;

namespace FatturaFacile.UnitTests.Communication;

/// <summary>The text, shape and letter rules of communication.</summary>
public sealed class CommunicationRulesTests
{
    /// <summary>Placeholders are listed once, filled and left as written without a value.</summary>
    [Fact]
    public void Text_FillsPlaceholders()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal) { ["name"] = "Anna\r\nRossi", ["long"] = new string('x', 2000) };

        Assert.Equal(["name", "a.b"], CommunicationText.Placeholders("{{ name }} {{a.b}}", "{{name}}", null));
        Assert.Equal("Anna Rossi {{ a.b }}", CommunicationText.Fill("{{ name }} {{ a.b }}", values, singleLine: true));
        Assert.Equal("Anna\r\nRossi", CommunicationText.Fill("{{name}}", values, singleLine: false));
        Assert.Equal(CommunicationText.MaxValueLength, CommunicationText.Fill("{{long}}", values, singleLine: false).Length);
        Assert.True(CommunicationText.HasStrayBraces("{{ Name }}"));
        Assert.True(CommunicationText.HasStrayBraces("open }}"));
        Assert.False(CommunicationText.HasStrayBraces("{{ name }} {one}"));
        Assert.False(CommunicationText.HasStrayBraces(null));
    }

    /// <summary>Recipients have the shape of their channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="recipient">The recipient.</param>
    /// <param name="valid">The expected answer.</param>
    [Theory]
    [InlineData(CommunicationChannelCodes.Email, "a@b.example", true)]
    [InlineData(CommunicationChannelCodes.Email, "a b@c.example", false)]
    [InlineData(CommunicationChannelCodes.Sms, "+41 79 123 45 67", true)]
    [InlineData(CommunicationChannelCodes.WhatsApp, "call me", false)]
    [InlineData(CommunicationChannelCodes.Telegram, "-100123", true)]
    [InlineData(CommunicationChannelCodes.Telegram, "@some_user", true)]
    [InlineData(CommunicationChannelCodes.Telegram, "some user", false)]
    [InlineData("fax", "123456", false)]
    [InlineData(CommunicationChannelCodes.Email, null, false)]
    public void Rules_CheckRecipients(string channel, string? recipient, bool valid) =>
        Assert.Equal(valid, CommunicationRules.IsRecipient(channel, recipient));

    /// <summary>Languages are normalized and variables bounded.</summary>
    [Fact]
    public void Rules_CheckLanguagesAndVariables()
    {
        using var document = JsonDocument.Parse("""{"a":"x","b":2,"c":null,"d":{"e":1}}""");
        var all = document.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
        var scalars = all.Where(p => !string.Equals(p.Key, "d", StringComparison.Ordinal)).ToDictionary(StringComparer.Ordinal);

        Assert.Equal("it-CH", CommunicationRules.NormalizeLocale("it_CH"));
        Assert.Equal("de", CommunicationRules.NormalizeLocale("de"));
        Assert.Null(CommunicationRules.NormalizeLocale("german"));
        Assert.True(CommunicationRules.AreVariables(null));
        Assert.True(CommunicationRules.AreVariables(scalars));
        Assert.False(CommunicationRules.AreVariables(all));
        Assert.Equal(["a", "b"], CommunicationText.Values(scalars).Keys.Order(StringComparer.Ordinal));
        Assert.True(CommunicationRules.IsCode("document.invoice"));
        Assert.False(CommunicationRules.IsCode("Bad"));
    }

    /// <summary>The letter wraps long lines and is named after its subject.</summary>
    [Fact]
    public void Letter_IsWritten()
    {
        var body = string.Join(' ', Enumerable.Repeat("word", 60)) + "\n" + new string('y', 120) + " 5€";

        var letter = LetterWriter.Write("Acme", new DateOnly(2027, 3, 1), "Rossi SA", "Offerta à 5", body);
        var plain = LetterWriter.Write("Acme", new DateOnly(2027, 3, 1), recipient: null, subject: null, "Hi");
        var content = Encoding.Latin1.GetString(letter.Content);

        Assert.Equal("offerta-a-5.pdf", letter.FileName);
        Assert.Equal("letter.pdf", plain.FileName);
        Assert.StartsWith("%PDF", content, StringComparison.Ordinal);
        Assert.Contains("Rossi SA", content, StringComparison.Ordinal);
        Assert.Contains("5EUR", content, StringComparison.Ordinal);
        Assert.DoesNotContain(new string('y', 100), content, StringComparison.Ordinal);
    }

    /// <summary>Server settings of the mail server are checked.</summary>
    /// <param name="key">The credential.</param>
    /// <param name="value">The value.</param>
    [Theory]
    [InlineData("port", "70000")]
    [InlineData("encryption", "ssl")]
    [InlineData("from_address", "nobody")]
    [InlineData("bot_token", "x")]
    public void Channel_RefusesBadCredentials(string key, string value)
    {
        var input = new ChannelInput
        {
            Driver = CommunicationDrivers.Smtp,
            Credentials = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { [key] = JsonSerializer.SerializeToElement(value) },
        };

        var result = new SaveChannelCommandValidator().Validate(new SaveChannelCommand(CommunicationChannelCodes.Email, input));

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "credentials." + key, StringComparison.Ordinal));
    }
}
