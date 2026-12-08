// <copyright file="IssueItalianVatCuCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Handles <see cref="IssueItalianVatCuCommand"/>.
/// </summary>
/// <param name="certifications">The certifications.</param>
/// <param name="reader">The reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueItalianVatCuCommandHandler(
    IRepository<ItalianVatCuCertification> certifications,
    ItalianVatCuReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<IssueItalianVatCuCommand, IReadOnlyList<ItalianVatCuDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ItalianVatCuDto>> Handle(IssueItalianVatCuCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Year, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatCuDto>> HandleCoreAsync(int year, CancellationToken cancellationToken)
    {
        var rows = await reader.ListAsync(year, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            throw ItalianVatCuRefusals.EmptyYear(year);
        }

        var drafts = rows.Count(c => string.Equals(c.Status, ItalianVatCuStatuses.Draft, StringComparison.Ordinal));
        if (drafts > 0)
        {
            throw ItalianVatCuRefusals.NotValid(drafts);
        }

        foreach (var certification in rows.Where(c => !c.IsIssued))
        {
            certification.Issue(clock.UtcNow);
            certifications.Update(certification);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(ItalianVatCuDto.From)];
    }
}
