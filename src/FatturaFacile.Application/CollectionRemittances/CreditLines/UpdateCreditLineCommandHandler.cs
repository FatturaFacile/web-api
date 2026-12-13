// <copyright file="UpdateCreditLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Handles <see cref="UpdateCreditLineCommand"/>.</summary>
/// <param name="lines">The credit lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateCreditLineCommandHandler(IRepository<BankCreditLine> lines, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCreditLineCommand, CreditLineDto>
{
    /// <inheritdoc/>
    public Task<CreditLineDto> Handle(UpdateCreditLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditLineDto> HandleCoreAsync(UpdateCreditLineCommand request, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.CreditLineNotFound();
        if (request.GrantedLimitAmount.Value < line.UtilizedAmount)
        {
            throw CollectionErrors.LimitBelowUtilization();
        }

        CreditLineRules.Apply(line, request);
        lines.Update(line);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CreditLineDto>(line);
    }
}
