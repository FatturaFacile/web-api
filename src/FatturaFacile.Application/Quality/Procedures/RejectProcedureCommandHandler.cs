// <copyright file="RejectProcedureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="RejectProcedureCommand"/>.</summary>
/// <param name="book">The procedure book.</param>
/// <param name="procedures">The procedures.</param>
/// <param name="records">The clock and the current user.</param>
/// <param name="access">The approval permission.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectProcedureCommandHandler(ProcedureBook book, IRepository<QualityProcedure> procedures, NonconformityBook records, ProcedureApproverAccess access, IUnitOfWork unitOfWork) : IRequestHandler<RejectProcedureCommand, ProcedureDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDto> Handle(RejectProcedureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDto> HandleCoreAsync(RejectProcedureCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        var procedure = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(procedure.Status, QualityVocabulary.PendingApproval, StringComparison.Ordinal))
        {
            throw QualityErrors.ProcedureNotPending(procedure.Status);
        }

        procedure.Status = QualityVocabulary.Rejected;
        procedure.RejectedAt = records.UtcNow;
        procedure.RejectedBy = records.UserId;
        procedure.RejectionReason = request.Reason.Value;
        procedures.Update(procedure);
        await book.AuditAsync(procedure, "QMS_PROCEDURE_REJECTED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(procedure);
    }
}
