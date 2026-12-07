// <copyright file="ValidateSwissVatXmlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="ValidateSwissVatXmlCommand"/>: the XML of the return is built and validated; a calculated return whose XML
/// is valid becomes "validated". A return that was not calculated is refused (422).
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="preparer">The XML preparer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ValidateSwissVatXmlCommandHandler(IRepository<SwissVatReturn> returns, SwissVatXmlPreparer preparer, IUnitOfWork unitOfWork)
    : IRequestHandler<ValidateSwissVatXmlCommand, SuisseTaxValidationResultDto>
{
    /// <inheritdoc/>
    public Task<SuisseTaxValidationResultDto> Handle(ValidateSwissVatXmlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SuisseTaxValidationResultDto> HandleCoreAsync(ValidateSwissVatXmlCommand command, CancellationToken cancellationToken)
    {
        var swissReturn = await returns.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ReturnMissing();
        if (string.Equals(swissReturn.Status, SwissVatVocabulary.ReturnDraft, StringComparison.Ordinal))
        {
            throw SwissVatRefusals.NotCalculated();
        }

        var document = await preparer.PrepareAsync(swissReturn, cancellationToken).ConfigureAwait(false);
        if (document.Validation.Valid && string.Equals(swissReturn.Status, SwissVatVocabulary.ReturnCalculated, StringComparison.Ordinal))
        {
            swissReturn.MarkValidated();
            returns.Update(swissReturn);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return document.Validation;
    }
}
