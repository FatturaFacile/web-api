// <copyright file="CheckReturnCreditNoteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.CustomerReturns;
using MediatR;

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// Handles <see cref="CheckReturnCreditNoteQuery"/> (Laravel "CustomerReturnController::creditNoteCheck").
/// </summary>
/// <param name="reader">The customer return reader.</param>
/// <param name="checker">The credit note checker.</param>
public sealed class CheckReturnCreditNoteQueryHandler(CustomerReturnReader reader, CreditNoteChecker checker) : IRequestHandler<CheckReturnCreditNoteQuery, CreditNoteCheckDto>
{
    /// <inheritdoc/>
    public Task<CreditNoteCheckDto> Handle(CheckReturnCreditNoteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditNoteCheckDto> HandleCoreAsync(CheckReturnCreditNoteQuery query, CancellationToken cancellationToken)
    {
        var customerReturn = await reader.RequireAsync(query.CustomerReturnId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var (check, _) = await checker.CheckAsync(customerReturn, query.CreditNoteDate.Value, cancellationToken).ConfigureAwait(false);
        return check;
    }
}
