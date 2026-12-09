// <copyright file="PrepareSelfBillingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="PrepareSelfBillingCommand"/> (Laravel "StatementService::prepareSelfBilling"): the document is numbered
/// "AF-year-00001" and its data stored on the statement, which becomes invoiced. An agent paid on salary has no invoice.
/// </summary>
/// <param name="reader">The statement reader.</param>
/// <param name="numbering">The statement numbering.</param>
/// <param name="statements">The statements.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PrepareSelfBillingCommandHandler(
    StatementReader reader,
    StatementNumbering numbering,
    IRepository<Statement> statements,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PrepareSelfBillingCommand, StatementDto>
{
    /// <inheritdoc/>
    public Task<StatementDto> Handle(PrepareSelfBillingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementDto> HandleCoreAsync(PrepareSelfBillingCommand command, CancellationToken cancellationToken)
    {
        var statement = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        StatementLifecycle.AssertStatus(statement, [StatementStatuses.Approved], StatementErrors.OnlyApprovedCanBeInvoiced);
        var (profile, representative) = await reader.AgentOfAsync(statement.AgentProfileId, cancellationToken).ConfigureAwait(false);
        if (profile is null)
        {
            throw AgentCommissionsErrors.Agent();
        }

        if (string.Equals(profile.SettlementChannel, SettlementChannels.Salary, StringComparison.Ordinal))
        {
            throw StatementErrors.OnSalary();
        }

        var issued = command.Date.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var number = await numbering.NextInvoiceAsync(issued.Year, cancellationToken).ConfigureAwait(false);
        var lines = await reader.LinesOfAsync(statement.Id, cancellationToken).ConfigureAwait(false);
        statement.MarkInvoiced(number, issued, SelfBillingPayloadBuilder.Build(statement, profile, representative, number, issued, lines));
        statements.Update(statement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(statement, cancellationToken).ConfigureAwait(false);
    }
}
