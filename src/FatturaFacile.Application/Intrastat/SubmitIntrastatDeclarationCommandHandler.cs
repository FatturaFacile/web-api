// <copyright file="SubmitIntrastatDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="SubmitIntrastatDeclarationCommand"/>: only a validated declaration can be submitted, and the date cannot be in the future.</summary>
/// <param name="store">The declarations.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitIntrastatDeclarationCommandHandler(
    IntrastatDeclarationStore store,
    IntrastatDeclarationPresenter presenter,
    IDateTimeProvider clock,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitIntrastatDeclarationCommand, IntrastatDeclarationDto>
{
    /// <inheritdoc/>
    public Task<IntrastatDeclarationDto> Handle(SubmitIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntrastatDeclarationDto> HandleCoreAsync(SubmitIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var submittedAt = request.SubmittedAt.Value ?? now;
        if (submittedAt > now)
        {
            throw IntrastatErrors.SubmittedInTheFuture();
        }

        if (!string.Equals(declaration.Status, IntrastatDeclarationStatuses.Validated, StringComparison.Ordinal))
        {
            throw IntrastatErrors.DeclarationNotValidated();
        }

        declaration.Status = IntrastatDeclarationStatuses.Submitted;
        declaration.SubmittedAt = submittedAt;
        declaration.SubmittedBy = currentUser.UserId;
        declaration.ProtocolNumber = request.ProtocolNumber.Value;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentWithLinesAsync(declaration, cancellationToken).ConfigureAwait(false);
    }
}
