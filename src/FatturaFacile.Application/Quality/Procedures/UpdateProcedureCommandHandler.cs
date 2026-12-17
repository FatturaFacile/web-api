// <copyright file="UpdateProcedureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="UpdateProcedureCommand"/>.</summary>
/// <param name="book">The procedure book.</param>
/// <param name="procedures">The procedures.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateProcedureCommandHandler(ProcedureBook book, IRepository<QualityProcedure> procedures, IUnitOfWork unitOfWork) : IRequestHandler<UpdateProcedureCommand, ProcedureDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDto> Handle(UpdateProcedureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDto> HandleCoreAsync(UpdateProcedureCommand request, CancellationToken cancellationToken)
    {
        var procedure = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (procedure.Status is not (QualityVocabulary.Draft or QualityVocabulary.Rejected))
        {
            throw QualityErrors.ProcedureNotEditable(procedure.Status);
        }

        procedure.Title = request.Title.Or(procedure.Title)!;
        procedure.Description = request.Description.Or(procedure.Description);
        procedure.OwnerId = request.OwnerId.Or(procedure.OwnerId);
        procedure.ReviewDueDate = request.ReviewDueDate.Or(procedure.ReviewDueDate);
        procedures.Update(procedure);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(procedure);
    }
}
