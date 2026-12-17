// <copyright file="ReviseProcedureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="ReviseProcedureCommand"/>.</summary>
/// <param name="book">The procedure book.</param>
/// <param name="procedures">The procedures.</param>
/// <param name="records">The clock and the current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReviseProcedureCommandHandler(ProcedureBook book, IRepository<QualityProcedure> procedures, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<ReviseProcedureCommand, ProcedureDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDto> Handle(ReviseProcedureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDto> HandleCoreAsync(ReviseProcedureCommand request, CancellationToken cancellationToken)
    {
        var procedure = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(procedure.Status, QualityVocabulary.Approved, StringComparison.Ordinal))
        {
            throw QualityErrors.ProcedureReviseOnlyApproved();
        }

        var versions = await procedures.ListAsync(x => x.Code == procedure.Code, cancellationToken).ConfigureAwait(false);
        var draft = new QualityProcedure
        {
            Code = procedure.Code,
            Version = versions.Max(x => x.Version) + 1,
            Title = procedure.Title,
            Description = procedure.Description,
            OwnerId = procedure.OwnerId,
            AuthorId = records.UserId,
            ReviewDueDate = procedure.ReviewDueDate,
        };
        await procedures.AddAsync(draft, cancellationToken).ConfigureAwait(false);
        await book.AuditAsync(draft, "QMS_PROCEDURE_REVISED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(draft);
    }
}
