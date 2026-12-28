// <copyright file="SubmitCensusDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="SubmitCensusDeclarationCommand"/>.
/// </summary>
/// <param name="declarations">The declarations.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitCensusDeclarationCommandHandler(
    IRepository<CensusDeclaration> declarations,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitCensusDeclarationCommand, CensusDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CensusDeclarationDto> Handle(SubmitCensusDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CensusDeclarationDto> HandleCoreAsync(SubmitCensusDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.CensusNotFound();
        if (string.Equals(declaration.Status, "submitted", StringComparison.Ordinal))
        {
            throw BeekeepingErrors.CensusSubmitted();
        }

        declaration.Status = "submitted";
        declaration.SubmittedAt = clock.UtcNow;
        declaration.SubmissionReference = request.SubmissionReference;
        declarations.Update(declaration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CensusViews.Create(declaration, DateOnly.FromDateTime(clock.UtcNow));
    }
}
