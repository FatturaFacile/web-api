// <copyright file="ProcessSurveyDispatchesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Campaigns;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Sends the due invitations one by one, saving after each so that nothing is sent twice. A refused message marks the
/// invitation as failed with the reason. SMS and WhatsApp go through the SMS port.
/// </summary>
/// <param name="dispatches">The invitations.</param>
/// <param name="templates">The rules.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="optOuts">The opt-outs.</param>
/// <param name="composer">The composer.</param>
/// <param name="mailer">The email port.</param>
/// <param name="sms">The SMS port.</param>
/// <param name="options">The survey settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProcessSurveyDispatchesCommandHandler(
    IRepository<SurveyDispatch> dispatches,
    IRepository<SurveyTemplate> templates,
    IRepository<Contact> contacts,
    IRepository<SurveyOptOut> optOuts,
    SurveyMessageComposer composer,
    ICrmCampaignMailer mailer,
    ISmsSender sms,
    IOptions<CustomerSatisfactionOptions> options,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ProcessSurveyDispatchesCommand, SurveyProcessResultDto>
{
    private const int ErrorMaxLength = 300;

    /// <inheritdoc/>
    public Task<SurveyProcessResultDto> Handle(ProcessSurveyDispatchesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SurveyProcessResultDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var due = (await dispatches
                .ListAsync(d => d.Status == SurveyVocabulary.Scheduled && d.ScheduledFor <= now, cancellationToken)
                .ConfigureAwait(false))
            .OrderBy(d => d.ScheduledFor)
            .Take(options.Value.BatchSize);
        var sent = 0;
        var failed = 0;
        var suppressed = 0;
        foreach (var dispatch in due)
        {
            await SendAsync(dispatch, cancellationToken).ConfigureAwait(false);
            sent += string.Equals(dispatch.Status, SurveyVocabulary.Sent, StringComparison.Ordinal) ? 1 : 0;
            failed += string.Equals(dispatch.Status, SurveyVocabulary.Failed, StringComparison.Ordinal) ? 1 : 0;
            suppressed += string.Equals(dispatch.Status, SurveyVocabulary.Suppressed, StringComparison.Ordinal) ? 1 : 0;
            dispatches.Update(dispatch);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new SurveyProcessResultDto(sent, failed, suppressed);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Whatever the provider throws marks this invitation as failed and the run goes on.")]
    private async Task SendAsync(SurveyDispatch dispatch, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(dispatch.SurveyTemplateId, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(dispatch.CustomerId, cancellationToken).ConfigureAwait(false);
        var email = string.Equals(dispatch.Channel, SurveyVocabulary.Email, StringComparison.Ordinal);
        var recipient = email ? contact?.Email : contact?.Phone;
        if (template is null || contact is null || string.IsNullOrWhiteSpace(recipient))
        {
            dispatch.Status = SurveyVocabulary.Suppressed;
            dispatch.ThrottleReason = SurveyVocabulary.MissingContact;
            return;
        }

        var customerId = dispatch.CustomerId;
        var channel = dispatch.Channel;
        if (await optOuts.AnyAsync(o => o.CustomerId == customerId && (o.Channel == null || o.Channel == channel), cancellationToken).ConfigureAwait(false))
        {
            dispatch.Status = SurveyVocabulary.Suppressed;
            dispatch.ThrottleReason = SurveyVocabulary.OptOut;
            return;
        }

        try
        {
            var message = composer.Compose(dispatch, template, contact.DisplayName);
            if (email)
            {
                await mailer.SendAsync(recipient, message.Subject, message.Body, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await sms.SendAsync(recipient, message.Body, cancellationToken).ConfigureAwait(false);
            }

            dispatch.Status = SurveyVocabulary.Sent;
            dispatch.SentAt = clock.UtcNow;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            dispatch.Status = SurveyVocabulary.Failed;
            dispatch.Metadata.Error = exception.Message.Length > ErrorMaxLength ? exception.Message[..ErrorMaxLength] : exception.Message;
        }
    }
}
