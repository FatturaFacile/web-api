// <copyright file="ApproveProcedureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="ApproveProcedureCommand"/>.</summary>
/// <param name="book">The procedure book.</param>
/// <param name="procedures">The procedures.</param>
/// <param name="records">The clock and the current user.</param>
/// <param name="access">The approval permission.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveProcedureCommandHandler(ProcedureBook book, IRepository<QualityProcedure> procedures, NonconformityBook records, ProcedureApproverAccess access, IUnitOfWork unitOfWork) : IRequestHandler<ApproveProcedureCommand, ProcedureDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDto> Handle(ApproveProcedureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDto> HandleCoreAsync(ApproveProcedureCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        var procedure = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(procedure.Status, QualityVocabulary.PendingApproval, StringComparison.Ordinal))
        {
            throw QualityErrors.ProcedureNotPending(procedure.Status);
        }

        if (procedure.AuthorId is { } author && author == records.UserId)
        {
            throw QualityErrors.ProcedureAuthorCannotApprove();
        }

        var previous = await procedures
            .ListAsync(x => x.Code == procedure.Code && x.Status == QualityVocabulary.Approved && x.Id != procedure.Id, cancellationToken)
            .ConfigureAwait(false);
        foreach (var old in previous)
        {
            old.Status = QualityVocabulary.Obsolete;
            procedures.Update(old);
            await book.AuditAsync(old, "QMS_PROCEDURE_OBSOLETE", cancellationToken).ConfigureAwait(false);
        }

        procedure.Status = QualityVocabulary.Approved;
        procedure.ApprovedAt = records.UtcNow;
        procedure.ApprovedBy = records.UserId;
        procedure.EffectiveDate ??= await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        procedures.Update(procedure);
        await book.AuditAsync(procedure, "QMS_PROCEDURE_APPROVED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(procedure);
    }
}
