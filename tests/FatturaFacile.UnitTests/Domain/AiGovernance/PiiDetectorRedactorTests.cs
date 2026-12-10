// <copyright file="PiiDetectorRedactorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.UnitTests.Domain.AiGovernance;

public sealed class PiiDetectorRedactorTests
{
    private static RedactionOptions Strict { get; } = new();

    [Fact]
    public void Redact_ReplacesIbansWithAndWithoutSpacesAndReusesThePlaceholderOfTheSameAccount()
    {
        var spaced = PiiDetectorRedactor.Redact("Pay CH93 0076 2011 6238 5295 7 and IT60X0542811101000000123456 now.", Strict);
        var twice = PiiDetectorRedactor.Redact("IBAN CH9300762011623852957 twice CH9300762011623852957.", Strict);

        Assert.Equal("Pay [IBAN_1] and [IBAN_2] now.", spaced.RedactedText);
        Assert.Equal("CH93 0076 2011 6238 5295 7", spaced.Mapping["[IBAN_1]"]);
        Assert.Equal("IBAN [IBAN_1] twice [IBAN_1].", twice.RedactedText);
        Assert.Single(twice.Mapping);
        Assert.Equal(2, twice.Counts[PiiEntityTypes.Iban]);
        Assert.Equal(2, twice.EntityCount);
        Assert.True(twice.HasEntities);
    }

    [Fact]
    public void Redact_CutsAnIbanAtTheLengthOfItsCountryAndFindsOneOfAnUnknownCountry()
    {
        var glued = PiiDetectorRedactor.Redact("ref CH9300762011623852957XYZ", Strict);
        var albanian = PiiDetectorRedactor.Redact("to AL47 2121 1009 0000 0002 3569 8741 please", Strict);
        var invalid = PiiDetectorRedactor.Redact("to CH9300762011623852958 please", Strict);

        Assert.Equal("ref [IBAN_1]XYZ", glued.RedactedText);
        Assert.Equal("to [IBAN_1] please", albanian.RedactedText);
        Assert.Equal("AL47 2121 1009 0000 0002 3569 8741", albanian.Mapping["[IBAN_1]"]);
        Assert.False(invalid.HasEntities);
    }

    [Fact]
    public void Redact_FindsSwissAndItalianIdentifiersAndChecksTheirDigits()
    {
        var swiss = PiiDetectorRedactor.Redact("AVS 756.1234.5678.97 UID CHE-123.456.788 MWST", Strict);
        var italian = PiiDetectorRedactor.Redact("CF RSSMRA80A01H501U PIVA 12345678903 IT12345678903", Strict);
        var wrong = PiiDetectorRedactor.Redact("AVS 756.1234.5678.98 CF RSSMRA80A01H501X PIVA 12345678904", Strict);

        Assert.Equal("AVS [AVS_1] UID [UID_1]", swiss.RedactedText);
        Assert.Equal("CHE-123.456.788 MWST", swiss.Mapping["[UID_1]"]);
        Assert.Equal("CF [CF_1] PIVA [PIVA_1] [PIVA_1]", italian.RedactedText);
        Assert.Equal(2, italian.Counts[PiiEntityTypes.Piva]);
        Assert.False(wrong.HasEntities);
    }

    [Fact]
    public void Redact_FindsEmailsPhonesAndCards()
    {
        var result = PiiDetectorRedactor.Redact("mail Mario.Rossi@Example.com tel +41 79 123 45 67 and 079 123 45 67 card 4111 1111 1111 1111", Strict);
        var again = PiiDetectorRedactor.Redact("a@b.ch and A@B.CH", Strict);
        var shortPhone = PiiDetectorRedactor.Redact("call 031 123 45", Strict);

        Assert.Equal("mail [EMAIL_1] tel [PHONE_1] and [PHONE_2] card [CARD_1]", result.RedactedText);
        Assert.Equal("[EMAIL_1] and [EMAIL_1]", again.RedactedText);
        Assert.False(shortPhone.HasEntities);
    }

    [Fact]
    public void Redact_FindsDatesOfBirthIpAddressesAndAddresses()
    {
        var result = PiiDetectorRedactor.Redact("born on 12.03.1985 from 192.168.1.10 and 2001:0db8:85a3:0000:0000:8a2e:0370:7334 via Via Roma 12, Milano CAP 20100", Strict);
        var german = PiiDetectorRedactor.Redact("Rechnung an Herr Hans Muster, Bahnhofstrasse 5, NPA 8001 Zürich", Strict);
        var plainDate = PiiDetectorRedactor.Redact("invoice of 12.03.1985", Strict);

        Assert.Equal("born on [DOB_1] from [IP_1] and [IP_2] via [ADDR_1], Milano [ADDR_2]", result.RedactedText);
        Assert.Equal("Rechnung an Herr [PER_1], [ADDR_1], [ADDR_2]", german.RedactedText);
        Assert.Equal("NPA 8001 Zürich", german.Mapping["[ADDR_2]"]);
        Assert.False(plainDate.HasEntities);
    }

    [Fact]
    public void Redact_FindsNamesOfTheDictionaryAndThoseAfterASalutationOrBeforeACompanyForm()
    {
        var options = new RedactionOptions { Persons = ["Anna Bianchi", "Bianchi Anna", "xy"], Organizations = ["Acme Verdi Srl"] };

        var result = PiiDetectorRedactor.Redact("Sig. Mario Rossi works at Acme Verdi Srl and Rossi SA with anna  BIANCHI", options);

        Assert.Equal("Sig. [PER_1] works at [ORG_1] and [ORG_2] with [PER_2]", result.RedactedText);
        Assert.Equal("Rossi SA", result.Mapping["[ORG_2]"]);
        Assert.Equal(2, result.Counts[PiiEntityTypes.Org]);
    }

    [Fact]
    public void Redact_BalancedModeKeepsOrganizationsAddressesDatesAndIpAddressesReadable()
    {
        var options = new RedactionOptions { Mode = RedactionModes.Balanced };

        var result = PiiDetectorRedactor.Redact("Sig. Rossi lives in Via Roma 1 at 10.0.0.1 Acme Srl and writes to a@b.ch", options);

        Assert.Equal("Sig. [PER_1] lives in Via Roma 1 at 10.0.0.1 Acme Srl and writes to [EMAIL_1]", result.RedactedText);
    }

    [Fact]
    public void Redact_SkipsTheKindsThePolicySwitchedOffAndAppliesTheOwnPatternsOfTheCompany()
    {
        var off = new RedactionOptions { DisabledTypes = [PiiEntityTypes.Email] };
        var custom = new RedactionOptions
        {
            CustomPatterns = new Dictionary<string, IReadOnlyList<string>> { [PiiEntityTypes.Iban] = ["/AB\\d{6}/i", "not a pattern", "/(/"] },
        };

        Assert.False(PiiDetectorRedactor.Redact("a@b.ch", off).HasEntities);
        Assert.Equal("code [IBAN_1] here", PiiDetectorRedactor.Redact("code ab123456 here", custom).RedactedText);
    }

    [Fact]
    public void Detect_ReturnsNothingForABlankTextAndKeepsTheMoreSpecificOfTwoOverlaps()
    {
        Assert.Empty(PiiDetectorRedactor.Detect("   ", Strict));
        Assert.Empty(PiiDetectorRedactor.Detect(string.Empty, Strict));

        var overlapping = PiiDetectorRedactor.Detect("CH9300762011623852957", Strict);

        Assert.Equal(PiiEntityTypes.Iban, Assert.Single(overlapping).Type);
        Assert.Throws<ArgumentNullException>(() => PiiDetectorRedactor.Detect(null!, Strict));
        Assert.Throws<ArgumentNullException>(() => PiiDetectorRedactor.Detect("x", null!));
    }

    [Fact]
    public void Rehydrate_RestoresPlaceholdersWrappedEscapedSpacedOrWrittenWithoutBrackets()
    {
        var mapping = new Dictionary<string, string> { ["[IBAN_1]"] = "CH93" };

        var restored = PiiDetectorRedactor.Rehydrate("see **[IBAN_1]** and \\[ iban 1 \\] and IBAN_1 and [IBAN_9]", mapping);

        Assert.Equal("see **CH93** and CH93 and CH93 and [IBAN_9]", restored);
        Assert.Equal("text", PiiDetectorRedactor.Rehydrate("text", new Dictionary<string, string>()));
        Assert.Equal(string.Empty, PiiDetectorRedactor.Rehydrate(string.Empty, mapping));
        Assert.Throws<ArgumentNullException>(() => PiiDetectorRedactor.Rehydrate(null!, mapping));
        Assert.Throws<ArgumentNullException>(() => PiiDetectorRedactor.Rehydrate("x", null!));
    }

    [Fact]
    public void PlaceholdersIn_ListsTheDistinctPlaceholdersOfAText()
    {
        Assert.Equal(["[IBAN_1]", "[PER_2]"], PiiDetectorRedactor.PlaceholdersIn("a [IBAN_1] b [IBAN_1] [PER_2] [XX_1]"));
        Assert.Throws<ArgumentNullException>(() => PiiDetectorRedactor.PlaceholdersIn(null!));
    }
}
