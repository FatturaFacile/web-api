// <copyright file="RecordingMailTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.IntegrationTests.Mail;

/// <summary>Keeps the messages instead of sending them, and can refuse them.</summary>
internal sealed class RecordingMailTransport : IMailTransport
{
    public List<OutgoingMail> Sent { get; } = [];

    public bool Refuses { get; set; }

    public bool IsConfigured => true;

    public Task SendAsync(OutgoingMail mail, CancellationToken cancellationToken)
    {
        if (Refuses)
        {
            throw new ServiceUnavailableException("mail_delivery_failed", "refused");
        }

        Sent.Add(mail);
        return Task.CompletedTask;
    }
}
