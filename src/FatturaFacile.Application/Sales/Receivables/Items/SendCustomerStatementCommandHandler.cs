// <copyright file="SendCustomerStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Queues the delivery of a statement. The mail transport is a documented stub: the dispatch is stored as queued.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="dispatches">The statement dispatch repository.</param>
/// <param name="currentUser">The current user.</param>
public sealed class SendCustomerStatementCommandHandler(
    CreditManagerGuard guard,
    IRepository<Contact> contacts,
    IRepository<CustomerStatementDispatch> dispatches,
    ICurrentUserService currentUser)
    : IRequestHandler<SendCustomerStatementCommand, StatementDispatchDto>
{
    /// <inheritdoc />
    public Task<StatementDispatchDto> Handle(SendCustomerStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementDispatchDto> HandleCoreAsync(SendCustomerStatementCommand request, CancellationToken cancellationToken)
    {

        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var customer = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        var recipient = string.IsNullOrWhiteSpace(request.Recipient.Value) ? customer.Email : request.Recipient.Value.Trim();
        if (string.IsNullOrWhiteSpace(recipient))
        {
            throw RequestValidationException.ForField("recipient", "The customer has no email address: provide a recipient.");
        }

        var dispatch = new CustomerStatementDispatch(request.CustomerId, request.From.Value!.Value, request.To.Value!.Value, recipient, string.IsNullOrEmpty(request.Locale.Value) ? "en" : request.Locale.Value);
        dispatch.RequestedByUser(currentUser.UserId);
        await dispatches.AddAsync(dispatch, cancellationToken).ConfigureAwait(false);
        return new StatementDispatchDto(dispatch.Id, dispatch.Status, dispatch.Recipient);
    }
}
