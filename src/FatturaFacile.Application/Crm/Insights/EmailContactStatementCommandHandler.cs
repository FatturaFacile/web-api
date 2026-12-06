// <copyright file="EmailContactStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Handles <see cref="EmailContactStatementCommand"/>.
/// </summary>
/// <param name="builder">The statement builder.</param>
/// <param name="mailer">The statement mailer.</param>
/// <param name="clock">The clock.</param>
public sealed class EmailContactStatementCommandHandler(ContactStatementBuilder builder, IStatementMailer mailer, IDateTimeProvider clock)
    : IRequestHandler<EmailContactStatementCommand, ContactStatementEmailDto>
{
    /// <inheritdoc/>
    public Task<ContactStatementEmailDto> Handle(EmailContactStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContactStatementEmailDto> HandleCoreAsync(EmailContactStatementCommand command, CancellationToken cancellationToken)
    {
        var statement = await builder.BuildAsync(command.ContactId, command.AsOf, cancellationToken).ConfigureAwait(false);
        var recipient = string.IsNullOrWhiteSpace(command.To) ? statement.Email : command.To.Trim();
        if (string.IsNullOrWhiteSpace(recipient))
        {
            throw RequestValidationException.ForField("to", "The to field is required when the contact has no email address.");
        }

        await mailer.SendAsync(statement, recipient, cancellationToken).ConfigureAwait(false);
        return new ContactStatementEmailDto(command.ContactId, recipient, statement.AsOf, clock.UtcNow, statement.TotalDue);
    }
}
