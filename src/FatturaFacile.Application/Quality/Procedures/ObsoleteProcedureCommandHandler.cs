// <copyright file="ObsoleteProcedureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="ObsoleteProcedureCommand"/>.</summary>
/// <param name="book">The procedure book.</param>
/// <param name="procedures">The procedures.</param>
/// <param name="access">The approval permission.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ObsoleteProcedureCommandHandler(ProcedureBook book, IRepository<QualityProcedure> procedures, ProcedureApproverAccess access, IUnitOfWork unitOfWork) : IRequestHandler<ObsoleteProcedureCommand, ProcedureDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDto> Handle(ObsoleteProcedureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDto> HandleCoreAsync(ObsoleteProcedureCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        var procedure = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(procedure.Status, QualityVocabulary.Approved, StringComparison.Ordinal))
        {
            throw QualityErrors.ProcedureObsoleteOnlyApproved();
        }

        procedure.Status = QualityVocabulary.Obsolete;
        procedures.Update(procedure);
        await book.AuditAsync(procedure, "QMS_PROCEDURE_OBSOLETE", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(procedure);
    }
}
