// <copyright file="CreateCreditLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Handles <see cref="CreateCreditLineCommand"/>.</summary>
/// <param name="lines">The credit lines.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCreditLineCommandHandler(IRepository<BankCreditLine> lines, IRepository<BankAccount> accounts, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateCreditLineCommand, CreditLineDto>
{
    /// <inheritdoc/>
    public Task<CreditLineDto> Handle(CreateCreditLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditLineDto> HandleCoreAsync(CreateCreditLineCommand request, CancellationToken cancellationToken)
    {
        var accountId = request.CompanyBankAccountId.Value!.Value;
        if (!await accounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
        {
            throw CollectionErrors.UnknownBankAccount();
        }

        var line = new BankCreditLine { CompanyBankAccountId = accountId, FacilityType = request.FacilityType.Value! };
        CreditLineRules.Apply(line, request);
        await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CreditLineDto>(line);
    }
}
