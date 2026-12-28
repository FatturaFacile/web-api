// <copyright file="SaveFiscalDeviceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates a device; the rules that depend on the country are checked by the handler.</summary>
public sealed class SaveFiscalDeviceCommandValidator : AbstractValidator<SaveFiscalDeviceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveFiscalDeviceCommandValidator"/> class.</summary>
    public SaveFiscalDeviceCommandValidator()
    {
        _ = When(c => c.Id is null, () =>
        {
            _ = RuleFor(c => c.Name).NotEmpty().OverridePropertyName("name");
            _ = RuleFor(c => c.CountryCode).NotEmpty().OverridePropertyName("country_code");
            _ = RuleFor(c => c.DriverProtocol).NotEmpty().OverridePropertyName("driver_protocol");
        });
        _ = RuleFor(c => c.Name).Must(v => v?.Trim().Length is null or > 0).MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(c => c.CountryCode).Must(v => v is null || FiscalCountries.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("country_code");
        _ = RuleFor(c => c.DriverProtocol).Must(v => v is null || FiscalDriverProtocols.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("driver_protocol");
        _ = RuleFor(c => c.MatricolaRt).MaximumLength(20).Matches("^[A-Za-z0-9]+$").When(c => !string.IsNullOrEmpty(c.MatricolaRt)).OverridePropertyName("matricola_rt");
        _ = RuleFor(c => c.IpAddressOrSerialPort).MaximumLength(120).OverridePropertyName("ip_address_or_serial_port");
        _ = RuleFor(c => c.Port).InclusiveBetween(1, 65535).OverridePropertyName("port");
        _ = RuleFor(c => c.TimeoutMs).InclusiveBetween(500, 60000).OverridePropertyName("timeout_ms");
        _ = RuleFor(c => c.UidMwst).MaximumLength(30).OverridePropertyName("uid_mwst");
        _ = RuleFor(c => c.VatDepartmentMapping).Must(v => v?.Values.All(d => d is >= 1 and <= 99) != false).OverridePropertyName("vat_department_mapping");
        _ = RuleFor(c => c.PaymentTerminalConfig).Must(BeValidTerminal).OverridePropertyName("payment_terminal_config");
        _ = RuleFor(c => c.DriverConfig).Must(BeValidSettings).OverridePropertyName("driver_config");
    }

    private static bool BeValidTerminal(FiscalTerminalConfig? config) => config is null || (IsKnown(config) && Fits(config));

    private static bool IsKnown(FiscalTerminalConfig config) =>
        (string.IsNullOrEmpty(config.Provider) || FiscalTerminalProviders.All.Contains(config.Provider, StringComparer.Ordinal)) && config.Port is null or (>= 1 and <= 65535);

    private static bool Fits(FiscalTerminalConfig config) =>
        new[] { config.TerminalId, config.MerchantId, config.ReaderId }.All(v => v?.Length is null or <= 60) && config.Host?.Length is null or <= 120;

    private static bool BeValidSettings(IReadOnlyDictionary<string, string?>? config) => config?.All(p => IsValidSetting(p.Key, p.Value)) != false;

    private static bool IsValidSetting(string key, string? value)
    {
        var length = value?.Length ?? 0;
        var tooShort = string.Equals(key, "webhook_secret", StringComparison.Ordinal) && length is > 0 and < 16;
        return length <= 255 && !tooShort;
    }
}
