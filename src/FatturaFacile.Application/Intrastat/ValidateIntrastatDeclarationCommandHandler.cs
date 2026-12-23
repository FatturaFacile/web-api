// <copyright file="ValidateIntrastatDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Handles <see cref="ValidateIntrastatDeclarationCommand"/>: a declaration with issues is refused with a 422 that lists them, one
/// without issues becomes validated.
/// </summary>
/// <param name="store">The declarations.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ValidateIntrastatDeclarationCommandHandler(
    IntrastatDeclarationStore store,
    IntrastatDeclarationPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ValidateIntrastatDeclarationCommand, IntrastatDeclarationDto>
{
    /// <inheritdoc/>
    public Task<IntrastatDeclarationDto> Handle(ValidateIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntrastatDeclarationDto> HandleCoreAsync(ValidateIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.LinesOfAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        var issues = IntrastatDeclarationValidator.Check(declaration, lines);
        if (issues.Count > 0)
        {
            IntrastatDeclarationStore.ReopenIfValidated(declaration);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw IntrastatDeclarationValidator.ToException(issues);
        }

        IntrastatDeclarationStore.MarkValidated(declaration, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentWithLinesAsync(declaration, cancellationToken).ConfigureAwait(false);
    }
}
