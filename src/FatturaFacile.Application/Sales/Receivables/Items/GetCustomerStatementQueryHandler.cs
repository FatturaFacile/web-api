// <copyright file="GetCustomerStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Builds the statement of a customer.
/// </summary>
/// <param name="builder">The statement builder.</param>
public sealed class GetCustomerStatementQueryHandler(
    CustomerStatementBuilder builder)
    : IRequestHandler<GetCustomerStatementQuery, CustomerStatementDto>
{
    /// <inheritdoc />
    public Task<CustomerStatementDto> Handle(GetCustomerStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<CustomerStatementDto> HandleCoreAsync(GetCustomerStatementQuery request, CancellationToken cancellationToken)
    {

        var filter = request.Filter;
        return builder.BuildAsync(
            request.CustomerId,
            ReceivablesFilterParser.Day(filter.From),
            ReceivablesFilterParser.Day(filter.To),
            ReceivablesFilterParser.Text(filter.Currency),
            cancellationToken);
    }
}
