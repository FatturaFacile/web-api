// <copyright file="SaveFreeTradeAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.TradeAgreements;

/// <summary>
/// Handles <see cref="SaveFreeTradeAgreementCommand"/>.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveFreeTradeAgreementCommandHandler(IRepository<FreeTradeAgreement> agreements, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveFreeTradeAgreementCommand, FreeTradeAgreementDto>
{
    /// <inheritdoc/>
    public Task<FreeTradeAgreementDto> Handle(SaveFreeTradeAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(FreeTradeAgreement agreement, SaveFreeTradeAgreementCommand command)
    {
        if (command.Name.HasValue)
        {
            agreement.Rename(command.Name.Value!);
        }

        if (command.PartnerCountries.HasValue)
        {
            agreement.SetPartnerCountries(command.PartnerCountries.Value!);
        }

        if (command.ValueThresholdEur.HasValue || command.ValueThresholdChf.HasValue)
        {
            agreement.SetThresholds(
                command.ValueThresholdEur.Or(agreement.ValueThresholdEur),
                command.ValueThresholdChf.Or(agreement.ValueThresholdChf));
        }

        if (command.ProofTypes.HasValue)
        {
            agreement.SetProofTypes(command.ProofTypes.Value!);
        }

        if (command.SupportsApprovedExporter.HasValue || command.SupportsRex.HasValue)
        {
            agreement.SetExporterSupport(
                command.SupportsApprovedExporter.HasValue ? command.SupportsApprovedExporter.Value ?? false : agreement.SupportsApprovedExporter,
                command.SupportsRex.HasValue ? command.SupportsRex.Value ?? false : agreement.SupportsRex);
        }

        if (command.DeclarationTemplates.HasValue)
        {
            agreement.SetDeclarationTemplates(command.DeclarationTemplates.Value!);
        }

        if (command.DeclarationTemplatesNoAuth.HasValue)
        {
            agreement.SetDeclarationTemplatesNoAuth(command.DeclarationTemplatesNoAuth.Value!);
        }

        if (command.Notes.HasValue)
        {
            agreement.SetNotes(command.Notes.Value);
        }

        if (command.IsActive.HasValue)
        {
            agreement.SetActive(command.IsActive.Value ?? true);
        }
    }

    private async Task<FreeTradeAgreementDto> HandleCoreAsync(SaveFreeTradeAgreementCommand command, CancellationToken cancellationToken)
    {
        FreeTradeAgreement agreement;
        if (command.Id is { } id)
        {
            agreement = await agreements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(FreeTradeAgreement), id);
            if (command.Code.HasValue)
            {
                agreement.Recode(command.Code.Value!);
            }
        }
        else
        {
            agreement = new FreeTradeAgreement(command.Code.Value!);
            await agreements.AddAsync(agreement, cancellationToken).ConfigureAwait(false);
        }

        Apply(agreement, command);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<FreeTradeAgreementDto>(agreement);
    }
}
