// <copyright file="CreateClmVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="CreateClmVersionCommand"/>.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="recorder">The version recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateClmVersionCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    ClmVersionRecorder recorder,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateClmVersionCommand, ClmVersionDto>
{
    /// <inheritdoc/>
    public Task<ClmVersionDto> Handle(CreateClmVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmVersionDto> HandleCoreAsync(CreateClmVersionCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var version = await recorder.RecordAsync(contract, command.ChangeSummary!, command.DiffPayload, command.DocumentFileId, cancellationToken).ConfigureAwait(false);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentVersion(version);
    }
}
