// <copyright file="AiPrivacyGuardrailTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Orchestration;
using FatturaFacile.Application.AiOrchestrator.Privacy;

namespace FatturaFacile.UnitTests.Application.AiOrchestrator;

public sealed class AiPrivacyGuardrailTests
{
    [Theory]
    [InlineData("Pay CH93 0076 2011 6238 5295 7 now", "Pay [IBAN_01] now")]
    [InlineData("Pay CH9300762011623852957 now", "Pay [IBAN_01] now")]
    [InlineData("IBAN IT60 X054 2811 1010 0000 0123 456 e basta", "IBAN [IBAN_01] e basta")]
    [InlineData("GB82 WEST 1234 5698 7654 32", "[IBAN_01]")]
    public void Redact_HidesValidIbans(string text, string expected)
    {
        var vault = new PiiRedactionVault();

        Assert.Equal(expected, AiPrivacyGuardrail.Redact(text, vault));
        Assert.Equal(1, vault.RedactedCount);
    }

    [Theory]
    [InlineData("CH93 0076 2011 6238 5295 8")]
    [InlineData("XX12 ABCD EFGH IJKL")]
    [InlineData("ZZ12 3456")]
    public void Redact_LeavesInvalidIbansAlone(string text)
    {
        var vault = new PiiRedactionVault();

        Assert.Equal(text, AiPrivacyGuardrail.Redact(text, vault));
        Assert.True(vault.IsEmpty);
    }

    [Fact]
    public void Redact_FindsASecondIbanInTheSameSentence()
    {
        var vault = new PiiRedactionVault();

        var result = AiPrivacyGuardrail.Redact("From CH93 0076 2011 6238 5295 7 e IT60 X054 2811 1010 0000 0123 456 done", vault);

        Assert.Equal("From [IBAN_01] e [IBAN_02] done", result);
        Assert.Equal(2, vault.RedactedCount);
    }

    [Fact]
    public void Redact_GivesTheSameValueTheSamePlaceholder()
    {
        var vault = new PiiRedactionVault();

        var result = AiPrivacyGuardrail.Redact("a@b.ch, c@d.ch, a@b.ch", vault);

        Assert.Equal("[EMAIL_01], [EMAIL_02], [EMAIL_01]", result);
        Assert.Equal(3, vault.RedactedCount);
        Assert.Equal("a@b.ch", vault.Original("[email_01]"));
        Assert.Null(vault.Original("[EMAIL_09]"));
    }

    [Fact]
    public void Redact_HidesAhvNumbersWithAValidCheckDigit()
    {
        var vault = new PiiRedactionVault();

        var result = AiPrivacyGuardrail.Redact("AHV 756.1234.5678.97 and 756.1234.5678.90", vault);

        Assert.Equal("AHV [AHV_01] and 756.1234.5678.90", result);
    }

    [Theory]
    [InlineData("UID CHE-123.456.789 MWST", "UID [UID_CH_01]")]
    [InlineData("UID che 123456789", "UID [UID_CH_01]")]
    [InlineData("Partita IVA IT12345678901 ok", "Partita IVA [PIVA_01] ok")]
    [InlineData("CF RSSMRA85T10A562S ok", "CF [CF_01] ok")]
    [InlineData("codice fiscale 12345678901 ok", "codice fiscale [CF_01] ok")]
    [InlineData("C.F.: 12345678901", "C.F.: [CF_01]")]
    [InlineData("P.IVA 12345678903 ok", "P.IVA [PIVA_01] ok")]
    [InlineData("order 12345678901 ok", "order 12345678901 ok")]
    [InlineData("amount 1234567890.12 ok", "amount 1234567890.12 ok")]
    public void Redact_HidesTheTaxIdentifiers(string text, string expected) =>
        Assert.Equal(expected, AiPrivacyGuardrail.Redact(text, new PiiRedactionVault()));

    [Theory]
    [InlineData("call +41 79 123 45 67 now")]
    [InlineData("call 0041791234567 now")]
    [InlineData("call +39 333 1234567 now")]
    [InlineData("call 091 123 45 67 now")]
    [InlineData("call 333 1234567 now")]
    public void Redact_HidesPhoneNumbers(string text)
    {
        var vault = new PiiRedactionVault();

        var result = AiPrivacyGuardrail.Redact(text, vault);

        Assert.Contains("[PHONE_01]", result, StringComparison.Ordinal);
        Assert.StartsWith("call ", result, StringComparison.Ordinal);
        Assert.EndsWith(" now", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Redact_HidesTheEntitiesTheCallerNames_LongestFirstAndWholeWordsOnly()
    {
        var vault = new PiiRedactionVault();
        var entities = new List<AiEntity>
        {
            new("person", "Rossi"),
            new("COMPANY", "Rossi Meccanica SA"),
            new("ADDRESS", "Via Roma 1"),
            new("OTHER", "ignored"),
            new("PERSON", "   "),
        };

        var result = AiPrivacyGuardrail.Redact("Rossi Meccanica SA, via roma 1, contact rossi; Rossini and ignored stay", vault, entities);

        Assert.Equal("[COMPANY_01], [ADDRESS_01], contact [PERSON_01]; Rossini and ignored stay", result);
    }

    [Fact]
    public void Redact_ReturnsABlankTextAsItIs()
    {
        var vault = new PiiRedactionVault();

        Assert.Equal("  ", AiPrivacyGuardrail.Redact("  ", vault));
        Assert.Equal(string.Empty, AiPrivacyGuardrail.Redact(string.Empty, vault));
        Assert.True(vault.IsEmpty);
    }

    [Fact]
    public void Rehydrate_PutsTheOriginalsBack_EvenWhenTheModelChangedTheCase()
    {
        var vault = new PiiRedactionVault();
        var scrubbed = AiPrivacyGuardrail.Redact("Mail a@b.ch and pay CH93 0076 2011 6238 5295 7", vault);

        var restored = AiPrivacyGuardrail.Rehydrate("Sent to [email_01] and [IBAN_01]; [PERSON_07] is unknown [x]", vault);

        Assert.Equal("Mail [EMAIL_01] and pay [IBAN_01]", scrubbed);
        Assert.Equal("Sent to a@b.ch and CH93 0076 2011 6238 5295 7; [PERSON_07] is unknown [x]", restored);
    }

    [Fact]
    public void Rehydrate_LeavesTheTextAloneWhenNothingWasHidden() =>
        Assert.Equal("[EMAIL_01]", AiPrivacyGuardrail.Rehydrate("[EMAIL_01]", new PiiRedactionVault()));

    [Fact]
    public void Guardrail_RefusesNullArguments()
    {
        var vault = new PiiRedactionVault();

        _ = Assert.Throws<ArgumentNullException>(() => AiPrivacyGuardrail.Redact(null!, vault));
        _ = Assert.Throws<ArgumentNullException>(() => AiPrivacyGuardrail.Redact("x", null!));
        _ = Assert.Throws<ArgumentNullException>(() => AiPrivacyGuardrail.Rehydrate(null!, vault));
        _ = Assert.Throws<ArgumentNullException>(() => AiPrivacyGuardrail.Rehydrate("x", null!));
        _ = Assert.Throws<ArgumentNullException>(() => vault.TokenFor(null!, "x"));
        _ = Assert.Throws<ArgumentNullException>(() => vault.TokenFor("X", null!));
        _ = Assert.Throws<ArgumentNullException>(() => vault.Original(null!));
    }

    [Fact]
    public void Vault_DescribesItselfWithoutRevealingAnything()
    {
        var vault = new PiiRedactionVault();
        _ = vault.TokenFor("EMAIL", "secret@example.com");

        Assert.Equal("1 entities, 1 occurrences", vault.ToString());
    }
}
