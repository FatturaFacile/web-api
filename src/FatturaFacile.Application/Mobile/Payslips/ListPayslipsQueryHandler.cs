// <copyright file="ListPayslipsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Handles <see cref="ListPayslipsQuery"/>: only the published documents of the signed-in user, newest period first.
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="user">The signed-in user.</param>
public sealed class ListPayslipsQueryHandler(IRepository<PayslipDocument> documents, ICurrentUserService user)
    : IRequestHandler<ListPayslipsQuery, PayslipPage>
{
    /// <inheritdoc/>
    public Task<PayslipPage> Handle(ListPayslipsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayslipPage> HandleCoreAsync(ListPayslipsQuery request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        var published = await documents.ListAsync(d => d.UserId == userId && d.PublishedAt != null, cancellationToken).ConfigureAwait(false);
        var matching = published
            .Where(d => (request.Type is null || string.Equals(d.DocumentType, request.Type, StringComparison.Ordinal)) && (request.Year is null || d.PeriodYear == request.Year))
            .OrderByDescending(d => d.PeriodYear)
            .ThenByDescending(d => d.PeriodMonth ?? 0)
            .ThenBy(d => d.Id)
            .ToList();
        var page = matching
            .Skip((request.Page - 1) * request.PerPage)
            .Take(request.PerPage)
            .Select(PayslipDocumentDto.From)
            .ToList();
        return new PayslipPage(page, matching.Count);
    }
}
