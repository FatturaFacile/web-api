// <copyright file="IPortalMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Delivers customer portal authentication emails (magic links and one-time passwords).
/// </summary>
public interface IPortalMailer
{
    /// <summary>Sends a magic-link sign-in email.</summary>
    /// <param name="mail">The magic-link email payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task SendMagicLinkAsync(PortalMagicLinkMail mail, CancellationToken cancellationToken);

    /// <summary>Sends a one-time password email.</summary>
    /// <param name="mail">The OTP email payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task SendOtpAsync(PortalOtpMail mail, CancellationToken cancellationToken);
}
