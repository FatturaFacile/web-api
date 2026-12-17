// <copyright file="SubmitProcedureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="SubmitProcedureCommand"/>.</summary>
/// <param name="book">The procedure book.</param>
/// <param name="procedures">The procedures.</param>
/// <param name="records">The clock and the current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitProcedureCommandHandler(ProcedureBook book, IRepository<QualityProcedure> procedures, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<SubmitProcedureCommand, ProcedureDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDto> Handle(SubmitProcedureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDto> HandleCoreAsync(SubmitProcedureCommand request, CancellationToken cancellationToken)
    {
        var procedure = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (procedure.Status is not (QualityVocabulary.Draft or QualityVocabulary.Rejected))
        {
            throw QualityErrors.ProcedureSubmitStatus(procedure.Status);
        }

        if (string.IsNullOrWhiteSpace(procedure.Description))
        {
            throw QualityErrors.ProcedureTextRequired();
        }

        procedure.Status = QualityVocabulary.PendingApproval;
        procedure.SubmittedAt = records.UtcNow;
        procedure.RejectedAt = null;
        procedure.RejectedBy = null;
        procedure.RejectionReason = null;
        procedures.Update(procedure);
        await book.AuditAsync(procedure, "QMS_PROCEDURE_SUBMITTED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(procedure);
    }
}
