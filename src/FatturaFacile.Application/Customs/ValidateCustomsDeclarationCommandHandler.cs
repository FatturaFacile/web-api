// <copyright file="ValidateCustomsDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="ValidateCustomsDeclarationCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="settings">The settings.</param>
/// <param name="checker">The checks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ValidateCustomsDeclarationCommandHandler(
    CustomsDeclarationStore store,
    IRepository<CustomsSettings> settings,
    CustomsDeclarationChecker checker,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ValidateCustomsDeclarationCommand, CustomsValidationResultDto>
{
    /// <inheritdoc/>
    public Task<CustomsValidationResultDto> Handle(ValidateCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsValidationResultDto> HandleCoreAsync(ValidateCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.ItemsAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        var found = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var (errors, warnings) = await checker.CheckAsync(declaration, lines, found.Count > 0 ? found[0] : null, cancellationToken).ConfigureAwait(false);
        declaration.Status = errors.Count == 0 ? CustomsDeclarationStatuses.Validated : CustomsDeclarationStatuses.Draft;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CustomsValidationResultDto(errors, warnings, declaration.Status);
    }
}
