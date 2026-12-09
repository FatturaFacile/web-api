// <copyright file="SendStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="SendStatementCommand"/> (Laravel "SendStatementHandler"): the PDF goes to the address of the request or to the
/// one of the agent, and the dispatch is noted on the statement once the message was handed to the mail transport.
/// </summary>
/// <param name="reader">The statement reader.</param>
/// <param name="renderer">The PDF renderer.</param>
/// <param name="mailer">The mail transport.</param>
/// <param name="statements">The statements.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendStatementCommandHandler(
    StatementReader reader,
    StatementPdfRenderer renderer,
    ICommissionStatementMailer mailer,
    IRepository<Statement> statements,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendStatementCommand, StatementDto>
{
    /// <inheritdoc/>
    public Task<StatementDto> Handle(SendStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? NonBlank(string? address) => string.IsNullOrWhiteSpace(address) ? null : address;

    private async Task<StatementDto> HandleCoreAsync(SendStatementCommand command, CancellationToken cancellationToken)
    {
        var statement = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var view = await reader.ShowAsync(statement, cancellationToken).ConfigureAwait(false);
        var recipient = NonBlank(command.Recipient.Value) ?? NonBlank(view.AgentEmail) ?? throw StatementErrors.MissingRecipient();
        var locale = ComplianceExportService.LocaleOf(command.Locale.Value);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["number"] = statement.Number,
            ["from"] = statement.PeriodStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["to"] = statement.PeriodEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["net"] = StatementPdfRenderer.Money(view.NetPayable),
            ["currency"] = statement.Currency,
        };
        var mail = new CommissionStatementMail(
            recipient,
            await renderer.LabelAsync("mail_subject", locale, parameters, cancellationToken).ConfigureAwait(false),
            await renderer.LabelAsync("mail_body", locale, parameters, cancellationToken).ConfigureAwait(false),
            StatementPdfRenderer.FileNameOf(statement.Number),
            await renderer.RenderAsync(view, locale, cancellationToken).ConfigureAwait(false));
        await mailer.SendAsync(mail, cancellationToken).ConfigureAwait(false);
        statement.RecordDispatch(recipient, clock.UtcNow);
        statements.Update(statement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(statement, cancellationToken).ConfigureAwait(false);
    }
}
