// <copyright file="SavePortalSettingCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Portal;
using FatturaFacile.Domain.Crm;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Portal;

public sealed class SavePortalSettingCommandValidatorTests
{
    private readonly Mock<IPortalAddressDirectory> _directory = new();
    private readonly SavePortalSettingCommandValidator _validator;

    public SavePortalSettingCommandValidatorTests()
    {
        _directory.Setup(d => d.IsSlugTakenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _directory.Setup(d => d.IsDomainTakenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _validator = new SavePortalSettingCommandValidator(_directory.Object);
    }

    [Fact]
    public async Task EmptyCommand_Passes() =>
        Assert.True((await _validator.ValidateAsync(new SavePortalSettingCommand())).IsValid);

    [Fact]
    public async Task ValidCommand_PassesAndChecksTheDirectoryCaseInsensitively()
    {
        var command = new SavePortalSettingCommand
        {
            PortalSlug = Set<string?>("Acme-1"),
            CustomDomain = Set<string?>("Portal.Acme.ch"),
            LogoUrl = Set<string?>("https://x.ch/l.png"),
            FaviconUrl = Set<string?>(null),
            PrivacyPolicyUrl = Set<string?>("https://x.ch/p"),
            PrimaryColor = Set<string?>("#AABBCC"),
            SecondaryColor = Set<string?>("#112233"),
            SupportEmail = Set<string?>("s@x.ch"),
            RequireOtp = Set<bool?>(true),
            AllowPartialPayments = Set<bool?>(false),
        };

        var result = await _validator.ValidateAsync(command);

        Assert.True(result.IsValid);
        _directory.Verify(d => d.IsSlugTakenAsync("acme-1", It.IsAny<CancellationToken>()), Times.Once);
        _directory.Verify(d => d.IsDomainTakenAsync("portal.acme.ch", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task TakenSlugAndDomain_AreRejected()
    {
        _directory.Setup(d => d.IsSlugTakenAsync("taken", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _directory.Setup(d => d.IsDomainTakenAsync("taken.ch", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var command = new SavePortalSettingCommand { PortalSlug = Set<string?>("taken"), CustomDomain = Set<string?>("taken.ch") };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(["custom_domain", "portal_slug"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task BlankSlugAndDomain_SkipTheDirectoryLookupAndFailTheFormat()
    {
        var command = new SavePortalSettingCommand { PortalSlug = Set<string?>(" "), CustomDomain = Set<string?>(" ") };

        var result = await _validator.ValidateAsync(command);

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "portal_slug", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "custom_domain", StringComparison.Ordinal));
        _directory.Verify(d => d.IsSlugTakenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task InvalidFormatsAndLengths_AreReported()
    {
        var command = new SavePortalSettingCommand
        {
            PortalSlug = Set<string?>("-bad-"),
            CustomDomain = Set<string?>("nodot"),
            LogoUrl = Set<string?>("http://x.ch/l.png"),
            FaviconUrl = Set<string?>("not a url"),
            PrivacyPolicyUrl = Set<string?>("https://x.ch/" + new string('p', PortalSetting.UrlMaxLength)),
            PrimaryColor = Set<string?>("red"),
            SecondaryColor = Set<string?>("#12345"),
            SupportEmail = Set<string?>("nope"),
            RequireOtp = Set<bool?>(null),
            AllowPartialPayments = Set<bool?>(null),
        };

        var result = await _validator.ValidateAsync(command);

        var names = result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var field in new[] { "portal_slug", "custom_domain", "logo_url", "favicon_url", "privacy_policy_url", "primary_color", "secondary_color", "support_email", "require_otp", "allow_partial_payments" })
        {
            Assert.Contains(field, names);
        }
    }

    [Fact]
    public async Task PresentNullValues_ClearTheFields()
    {
        var command = new SavePortalSettingCommand
        {
            PortalSlug = Set<string?>(null),
            CustomDomain = Set<string?>(null),
            LogoUrl = Set<string?>(null),
            PrimaryColor = Set<string?>(null),
            SupportEmail = Set<string?>(null),
        };

        Assert.True((await _validator.ValidateAsync(command)).IsValid);
    }
}
