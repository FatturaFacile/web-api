// <copyright file="FactorCodeDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Issues a one-time code and delivers it through the e-mail transport (<see cref="IAuthMailer"/>) or the SMS
/// transport (<see cref="ISmsSender"/>).
/// </summary>
/// <param name="codes">The one-time code store.</param>
/// <param name="mailer">The mail transport.</param>
/// <param name="sms">The SMS transport.</param>
/// <param name="clock">The clock.</param>
public sealed class FactorCodeDispatcher(IOneTimeCodeStore codes, IAuthMailer mailer, ISmsSender sms, IDateTimeProvider clock)
{
    /// <summary>The error code of an SMS request for an account without a phone number.</summary>
    public const string SmsNotConfiguredCode = "two_factor_sms_not_configured";

    /// <summary>The validity of a delivered code.</summary>
    public static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Issues and delivers a code.
    /// </summary>
    /// <param name="profile">The account.</param>
    /// <param name="method">The channel ("email" or "sms").</param>
    /// <param name="phoneOverride">A phone number to use instead of the stored one (SMS enrolment).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the code was handed to the transport.</returns>
    public Task SendAsync(FactorProfile profile, string method, string? phoneOverride, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(method);
        return SendCoreAsync(profile, method, phoneOverride, cancellationToken);
    }

    private async Task SendCoreAsync(FactorProfile profile, string method, string? phoneOverride, CancellationToken cancellationToken)
    {
        var expiresAt = clock.UtcNow.Add(CodeLifetime);
        if (string.Equals(method, FactorMethods.Email, StringComparison.Ordinal))
        {
            var code = await codes.IssueAsync(profile.Id, method, CodeLifetime, cancellationToken).ConfigureAwait(false);
            await mailer.SendAsync(new AuthMail(AuthMailKind.TwoFactorCode, profile.Email, profile.Name, profile.Locale, code, expiresAt), cancellationToken).ConfigureAwait(false);
            return;
        }

        if (!string.Equals(method, FactorMethods.Sms, StringComparison.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(method), method, "Only the e-mail and SMS channels deliver codes.");
        }

        var destination = phoneOverride ?? profile.SmsPhone ?? throw new BusinessRuleViolationException(SmsNotConfiguredCode, "No phone number is configured for the SMS factor.");
        var smsCode = await codes.IssueAsync(profile.Id, method, CodeLifetime, cancellationToken).ConfigureAwait(false);
        await sms.SendAsync(destination, $"Your Fattura Facile verification code is {smsCode}. It expires in 10 minutes.", cancellationToken).ConfigureAwait(false);
    }
}
