// <copyright file="UpdateTenantReportSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FluentValidation;

namespace FatturaFacile.Application.Reports.TenantSettings;

/// <summary>
/// Validates <see cref="UpdateTenantReportSettingsCommand"/>.
/// </summary>
public sealed class UpdateTenantReportSettingsCommandValidator : AbstractValidator<UpdateTenantReportSettingsCommand>
{
    private const int MaxRateLimit = 100000;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTenantReportSettingsCommandValidator"/> class.
    /// </summary>
    public UpdateTenantReportSettingsCommandValidator()
    {
        _ = RuleFor(c => c.Timezone).NotEmpty().Must(IsTimeZone).WithMessage("The timezone field must be a valid timezone.");
        _ = RuleFor(c => c.DefaultFrequency).NotEmpty().Must(value => value is null || ReportFrequencies.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected default frequency is invalid.");
        _ = RuleFor(c => c.DefaultSendTime).NotEmpty().Matches(ReportPatterns.TimeOfDay).WithMessage("The default send time field format is invalid.");
        _ = RuleFor(c => c.SenderName).MaximumLength(160);
        _ = RuleFor(c => c.SenderEmail).EmailAddress().MaximumLength(190);
        _ = RuleFor(c => c.LogoUrl).MaximumLength(500);
        _ = RuleFor(c => c.PrimaryColor).NotEmpty().Matches(ReportPatterns.HexColor).WithMessage("The primary color field format is invalid.");
        _ = RuleFor(c => c.SecondaryColor).NotEmpty().Matches(ReportPatterns.HexColor).WithMessage("The secondary color field format is invalid.");
        _ = RuleFor(c => c.CustomHeaderHtml).MaximumLength(5000);
        _ = RuleFor(c => c.CustomFooterHtml).MaximumLength(5000);
        _ = RuleFor(c => c.EnabledModules).NotEmpty();
        _ = RuleForEach(c => c.EnabledModules).Must(module => ReportModules.All.Contains(module, StringComparer.Ordinal))
            .WithMessage("The selected enabled module is invalid.");
        _ = RuleFor(c => c.RateLimitPerHour).NotNull().InclusiveBetween(1, MaxRateLimit);
    }

    private static bool IsTimeZone(string? value) =>
        value is null || TimeZoneInfo.TryFindSystemTimeZoneById(value, out _);
}
