// <copyright file="ListBankStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="ListBankStatementsQuery"/>: the statements without their lines, newest first.
/// </summary>
/// <param name="statements">The statement repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBankStatementsQueryHandler(IRepository<BankStatement> statements, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBankStatementsQuery, GridResult<BankStatementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BankStatementDto>> Handle(ListBankStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = statements.Query();
        if (request.Status is { } status)
        {
            query = query.Where(s => s.Status == status);
        }

        if (request.SourceFormat is { } format)
        {
            query = query.Where(s => s.SourceFormat == format);
        }

        if (!string.IsNullOrWhiteSpace(request.Iban))
        {
            var iban = IbanChecks.Normalize(request.Iban);
            query = query.Where(s => s.AccountIban == iban);
        }

        return gridQuery.ExecuteAsync(
            query.OrderByDescending(s => s.StatementDate).ThenByDescending(s => s.CreatedAt).ThenBy(s => s.Id),
            BankStatementListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<BankStatementDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
