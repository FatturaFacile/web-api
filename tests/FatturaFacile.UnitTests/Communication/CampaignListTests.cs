// <copyright file="CampaignListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Communication;

/// <summary>The recipient lists of mail merge and the messages written from them.</summary>
public sealed class CampaignListTests
{
    /// <summary>Tabs, semicolons and commas separate, quotes protect, and values are kept as written.</summary>
    /// <param name="text">The list.</param>
    [Theory]
    [InlineData("Name;E-mail;Amount\r\n\"Rossi; SA\";a@example.ch;1.234,50\r\n")]
    [InlineData("Name\tE-mail\tAmount\nRossi; SA\ta@example.ch\t1.234,50")]
    [InlineData("\uFEFFName,E-mail,Amount\n\"Rossi; SA\",a@example.ch,\"1.234,50\"")]
    public void Parse_ReadsTheUsualFormats(string text)
    {
        var list = CampaignListParser.Parse(text, null);

        Assert.Equal(["name", "e_mail", "amount"], list.Columns.Select(c => c.Name));
        Assert.Equal("e_mail", list.EmailColumn);
        Assert.Equal(["Rossi; SA", "a@example.ch", "1.234,50"], Assert.Single(list.Rows));
    }

    /// <summary>Refused rows are reported with their line and repeated addresses are sent once.</summary>
    [Fact]
    public void Parse_ReportsRefusedAndRepeatedRows()
    {
        var text = "email;name\na@example.ch;A\n;B\nnot-an-address;C\nA@EXAMPLE.CH;D\nd@example.ch;D;extra\ne@example.ch;" + new string('x', CampaignListLimits.MaxValueLength + 1);

        var list = CampaignListParser.Parse(text, null);

        Assert.Single(list.Rows);
        Assert.Equal(1, list.Duplicates);
        Assert.Equal(
            [(3, "missing_email"), (4, "invalid_email"), (6, "too_many_values"), (7, "value_too_long")],
            list.Issues.Select(i => (i.Line, i.Reason)));
    }

    /// <summary>A list without a header, unusual headers and a chosen column are handled.</summary>
    [Fact]
    public void Parse_NamesTheFields()
    {
        var headless = CampaignListParser.Parse("Anna;a@example.ch", null);
        var odd = CampaignListParser.Parse("Città;Città;1° anno;;Contatto\nLugano;Bern;x;y;a@example.ch", null);
        var chosen = CampaignListParser.Parse("email;other\na@example.ch;b@example.ch", "other");

        Assert.Equal(["field_1", "email"], headless.Columns.Select(c => c.Name));
        Assert.Equal(["citta", "citta_2", "f_1_anno", "field_4", "contatto"], odd.Columns.Select(c => c.Name));
        Assert.Equal("contatto", odd.EmailColumn);
        Assert.Equal("other", chosen.EmailColumn);
    }

    /// <summary>An empty list, an unknown column, no address and too many rows or columns are refused.</summary>
    [Fact]
    public void Parse_RefusesUnusableLists()
    {
        var rows = "email\n" + string.Join('\n', Enumerable.Range(0, CampaignListLimits.MaxRecipients + 1).Select(i => string.Create(CultureInfo.InvariantCulture, $"a{i}@example.ch")));
        var columns = string.Join(';', Enumerable.Range(0, CampaignListLimits.MaxColumns + 1).Select(i => "c" + i.ToString(CultureInfo.InvariantCulture)));

        Assert.Equal("communication_list_invalid", Code(" \n ", null));
        Assert.Equal("communication_list_invalid", Code("name\nAnna", null));
        Assert.Equal("communication_list_unknown_column", Code("email\na@example.ch", "nope"));
        Assert.Equal("communication_list_too_large", Code(rows, null));
        Assert.Equal("communication_list_too_large", Code(columns, null));

        static string Code(string text, string? column) =>
            Assert.Throws<FieldRuleViolationException>(() => CampaignListParser.Parse(text, column)).Code;
    }

    /// <summary>The text is filled from the columns of the list, which win over the built-in values.</summary>
    [Fact]
    public void Render_FillsTheFieldsOfTheList()
    {
        var campaign = new CommunicationCampaign { Name = "Hours", Subject = "{{campaign_name}} {{date}}", Body = "Hi {{ name }}, {{email}}" };
        var member = new CampaignMember(null, "a@example.ch", null)
        {
            Fields = new Dictionary<string, string>(StringComparer.Ordinal) { ["name"] = "Anna" },
        };

        var (subject, body) = CampaignMessage.Render(campaign, member, new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc));

        Assert.Equal("Hours 2026-03-01", subject);
        Assert.Equal("Hi Anna, a@example.ch", body);
    }

    /// <summary>Unknown fields and stray braces are refused before anything is written.</summary>
    /// <param name="body">The text.</param>
    /// <param name="code">The expected code, or <see langword="null"/> when the text is fine.</param>
    [Theory]
    [InlineData("Hi {{name}} {{date}}", null)]
    [InlineData("Hi {{town}}", "communication_missing_variables")]
    [InlineData("Hi {{Name}}", "communication_stray_braces")]
    [InlineData("Hi {{name", "communication_stray_braces")]
    public void EnsurePlaceholders_ChecksTheText(string body, string? code)
    {
        var campaign = new CommunicationCampaign { Name = "x", Body = body };

        var refused = Record.Exception(() => CampaignMessage.EnsurePlaceholders(campaign, [new CampaignListColumn("name", "Name")]));

        Assert.Equal(code, (refused as FieldRuleViolationException)?.Code);
    }

    /// <summary>A sent list needs a text within the limit.</summary>
    [Fact]
    public void InputValidator_LimitsTheText()
    {
        var validator = new CampaignListInputValidator();

        Assert.True(validator.Validate(new CampaignListInput { Text = "email" }).IsValid);
        Assert.False(validator.Validate(new CampaignListInput()).IsValid);
        Assert.False(validator.Validate(new CampaignListInput { Text = new string('x', CampaignListLimits.MaxTextLength + 1) }).IsValid);
    }
}
