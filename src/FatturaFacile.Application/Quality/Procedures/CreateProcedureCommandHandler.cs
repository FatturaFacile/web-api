// <copyright file="CreateProcedureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Handles <see cref="CreateProcedureCommand"/>.</summary>
/// <param name="book">The procedure book.</param>
/// <param name="procedures">The procedures.</param>
/// <param name="records">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateProcedureCommandHandler(ProcedureBook book, IRepository<QualityProcedure> procedures, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<CreateProcedureCommand, ProcedureDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDto> Handle(CreateProcedureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDto> HandleCoreAsync(CreateProcedureCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code.Value!;
        if (await procedures.AnyAsync(x => x.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw QualityErrors.ProcedureCodeExists();
        }

        var procedure = new QualityProcedure
        {
            Code = code,
            Version = 1,
            Title = request.Title.Value!,
            Description = request.Description.Value,
            OwnerId = request.OwnerId.Value,
            AuthorId = records.UserId,
            ReviewDueDate = request.ReviewDueDate.Value,
        };
        await procedures.AddAsync(procedure, cancellationToken).ConfigureAwait(false);
        await book.AuditAsync(procedure, "QMS_PROCEDURE_DRAFTED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(procedure);
    }
}
