// <copyright file="GetGeneralLedgerEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.DTOs;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Queries;

/// <summary>
/// Handler for <see cref="GetGeneralLedgerEntriesQuery"/>: lists the entries of the module journal.
/// </summary>
/// <param name="journal">The desktop prima nota on the module journal.</param>
public sealed class GetGeneralLedgerEntriesQueryHandler(DesktopJournal journal) : IRequestHandler<GetGeneralLedgerEntriesQuery, IReadOnlyList<GeneralLedgerEntryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GeneralLedgerEntryDto>> Handle(GetGeneralLedgerEntriesQuery request, CancellationToken cancellationToken) =>
        journal.ListAsync(cancellationToken);
}
