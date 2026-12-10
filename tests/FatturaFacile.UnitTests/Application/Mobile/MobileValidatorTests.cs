// <copyright file="MobileValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202, SA1204 // Tests read top-down after the shared helpers.

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mobile.Approvals;
using FatturaFacile.Application.Mobile.Auth;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Mobile.Payslips;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileValidatorTests
{
    private static readonly string Challenge = new('c', 43);

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    [Fact]
    public void Register_AcceptsACompleteRegistration()
    {
        var result = new RegisterDeviceCommandValidator().Validate(new RegisterDeviceCommand("d", "Pixel", "ios", "1.0", true, "tok", "apns"));

        Assert.True(result.IsValid);
        Assert.True(new RegisterDeviceCommandValidator().Validate(new RegisterDeviceCommand("d", null, "android_rugged_zebra", null, null, null, null)).IsValid);
    }

    [Fact]
    public void Register_RequiresTheDeviceAndThePlatform()
    {
        var result = new RegisterDeviceCommandValidator().Validate(new RegisterDeviceCommand(null, null, null, null, null, null, null));

        Assert.Equal(["Platform", "device_id"], Fields(result));
    }

    [Fact]
    public void Register_RejectsTooLongValuesAndUnknownChoices()
    {
        var result = new RegisterDeviceCommandValidator().Validate(new RegisterDeviceCommand(new string('d', 192), new string('n', 192), "windows", new string('v', 31), null, "tok", "sms"));

        Assert.Equal(["Platform", "app_version", "device_id", "device_name", "push_provider"], Fields(result));
    }

    [Fact]
    public void Exchange_ChecksTheCodeTheVerifierAndTheDevice()
    {
        var valid = new ExchangePkceCodeCommand("code", Challenge, "d", null, "android", null, null, null, null);
        var missing = new ExchangePkceCodeCommand(null, null, null, null, null, null, null, null, null);
        var shortVerifier = valid with { CodeVerifier = "short" };
        var longVerifier = valid with { CodeVerifier = new string('v', 129) };

        Assert.True(new ExchangePkceCodeCommandValidator().Validate(valid).IsValid);
        Assert.Equal(["Code", "Platform", "code_verifier", "device_id"], Fields(new ExchangePkceCodeCommandValidator().Validate(missing)));
        Assert.Equal(["code_verifier"], Fields(new ExchangePkceCodeCommandValidator().Validate(shortVerifier)));
        Assert.Equal(["code_verifier"], Fields(new ExchangePkceCodeCommandValidator().Validate(longVerifier)));
    }

    [Fact]
    public void Authorize_ChecksTheCredentialsAndTheChallenge()
    {
        var valid = new AuthorizePkceCommand("a@b.test", "pw", Challenge, "S256");

        Assert.True(new AuthorizePkceCommandValidator().Validate(valid).IsValid);
        Assert.Equal(["Email", "Password", "code_challenge", "code_challenge_method"], Fields(new AuthorizePkceCommandValidator().Validate(new AuthorizePkceCommand(null, null, null, null))));
        Assert.Equal(["code_challenge"], Fields(new AuthorizePkceCommandValidator().Validate(valid with { CodeChallenge = "short" })));
        Assert.Equal(["code_challenge"], Fields(new AuthorizePkceCommandValidator().Validate(valid with { CodeChallenge = new string('c', 129) })));
        Assert.Equal(["code_challenge_method"], Fields(new AuthorizePkceCommandValidator().Validate(valid with { CodeChallengeMethod = "plain" })));
    }

    [Fact]
    public void Biometric_RequiresTheFlag()
    {
        Assert.True(new UpdateBiometricCommandValidator().Validate(new UpdateBiometricCommand(false)).IsValid);
        Assert.Equal(["biometric_enrolled"], Fields(new UpdateBiometricCommandValidator().Validate(new UpdateBiometricCommand(null))));
    }

    [Fact]
    public void PushToken_RequiresTheTokenAndChecksTheOptionalFields()
    {
        Assert.True(new UpdatePushTokenCommandValidator().Validate(new UpdatePushTokenCommand("tok", "fcm", "1.0")).IsValid);
        Assert.Equal(["push_token"], Fields(new UpdatePushTokenCommandValidator().Validate(new UpdatePushTokenCommand(null, null, null))));
        Assert.Equal(["app_version", "push_provider"], Fields(new UpdatePushTokenCommandValidator().Validate(new UpdatePushTokenCommand("tok", "sms", new string('v', 31)))));
    }

    [Fact]
    public void Manifest_NeedsAtLeastOneValidEntity()
    {
        var valid = new UpdateManifestCommand([new ManifestEntryInput("products", null, 0, 0)]);

        Assert.True(new UpdateManifestCommandValidator().Validate(valid).IsValid);
        Assert.Equal(["Entities"], Fields(new UpdateManifestCommandValidator().Validate(new UpdateManifestCommand(null))));
        Assert.Equal(["Entities"], Fields(new UpdateManifestCommandValidator().Validate(new UpdateManifestCommand([]))));
        var invalid = new UpdateManifestCommandValidator().Validate(new UpdateManifestCommand([new ManifestEntryInput(null, null, null, null), new ManifestEntryInput(new string('e', 61), null, -1, -1)]));
        Assert.Equal(
            ["Entities[0].EntityName", "Entities[0].RecordCount", "Entities[0].StorageBytes", "Entities[1].EntityName", "Entities[1].RecordCount", "Entities[1].StorageBytes"],
            Fields(invalid));
    }

    [Fact]
    public void TenantDevices_RejectsAUserThatIsNotAnIdentifier()
    {
        var validator = new ListTenantDevicesQueryValidator();

        Assert.True(validator.Validate(new ListTenantDevicesQuery(new GridRequest(), null)).IsValid);
        Assert.True(validator.Validate(new ListTenantDevicesQuery(new GridRequest(), " ")).IsValid);
        Assert.True(validator.Validate(new ListTenantDevicesQuery(new GridRequest(), Guid.NewGuid().ToString())).IsValid);
        Assert.Equal(["user_id"], Fields(validator.Validate(new ListTenantDevicesQuery(new GridRequest(), "nope"))));
    }

    [Fact]
    public void Inbox_ChecksThePaging()
    {
        var validator = new ListApprovalsQueryValidator();

        Assert.True(validator.Validate(new ListApprovalsQuery()).IsValid);
        Assert.True(validator.Validate(new ListApprovalsQuery(3, 200)).IsValid);
        Assert.Equal(["Page", "per_page"], Fields(validator.Validate(new ListApprovalsQuery(0, 0))));
        Assert.Equal(["per_page"], Fields(validator.Validate(new ListApprovalsQuery(1, 201))));
    }

    [Fact]
    public void Decision_ChecksTheDecisionTheCommentAndTheKey()
    {
        var validator = new DecideApprovalCommandValidator();

        Assert.True(validator.Validate(new DecideApprovalCommand(Guid.NewGuid(), "approved", "ok", "key")).IsValid);
        Assert.True(validator.Validate(new DecideApprovalCommand(Guid.NewGuid(), "rejected", null, null)).IsValid);
        Assert.Equal(["Decision"], Fields(validator.Validate(new DecideApprovalCommand(Guid.NewGuid(), null, null, null))));
        Assert.Equal(["Decision"], Fields(validator.Validate(new DecideApprovalCommand(Guid.NewGuid(), "maybe", null, null))));
        Assert.Equal(["Comment", "idempotency_key"], Fields(validator.Validate(new DecideApprovalCommand(Guid.NewGuid(), "approved", new string('c', 1001), new string('k', 101)))));
    }

    [Fact]
    public void Publish_AcceptsAPdfAndRejectsTheRest()
    {
        var validator = new PublishPayslipCommandValidator();
        byte[] pdf = [.. "%PDF-1.4 body"u8];
        var valid = new PublishPayslipCommand(Guid.NewGuid(), "payslip", 2026, 6, "June", "CH", pdf.Length, pdf);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { PeriodMonth = null, Country = null, DocumentType = "cu" }).IsValid);
        Assert.Equal(
            ["Country", "document_type", "period_month", "period_year", "user_id"],
            Fields(validator.Validate(valid with { UserId = null, DocumentType = "invoice", PeriodYear = 1999, PeriodMonth = 13, Country = "FR" })));
        Assert.Equal(
            ["Title", "document_type", "period_year", "user_id"],
            Fields(validator.Validate(new PublishPayslipCommand(null, null, null, null, null, null, pdf.Length, pdf))));
    }

    [Fact]
    public void Publish_RequiresTheFileAndChecksItsSizeAndType()
    {
        var validator = new PublishPayslipCommandValidator();
        byte[] pdf = [.. "%PDF-1.4 body"u8];
        var valid = new PublishPayslipCommand(Guid.NewGuid(), "payslip", 2026, null, "June", null, pdf.Length, pdf);
        byte[] text = [.. "not a pdf"u8];

        Assert.Equal(["file"], Fields(validator.Validate(valid with { FileLength = null, File = null })));
        Assert.Equal(["file"], Fields(validator.Validate(valid with { FileLength = PublishPayslipCommandValidator.MaxFileBytes + 1, File = null })));
        Assert.Equal(["file"], Fields(validator.Validate(valid with { File = text, FileLength = text.Length })));
        Assert.Equal(["file"], Fields(validator.Validate(valid with { File = null })));
        Assert.True(validator.Validate(valid with { FileLength = PublishPayslipCommandValidator.MaxFileBytes }).IsValid);
        Assert.Equal(["Title"], Fields(validator.Validate(valid with { Title = new string('t', 192) })));
        Assert.Equal(["Title"], Fields(validator.Validate(valid with { Title = string.Empty })));
    }
}
