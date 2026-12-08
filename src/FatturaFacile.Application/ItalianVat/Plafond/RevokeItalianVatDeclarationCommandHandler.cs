// <copyright file="RevokeItalianVatDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Handles <see cref="RevokeItalianVatDeclarationCommand"/>.
/// </summary>
/// <param name="declarations">The declaration repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeItalianVatDeclarationCommandHandler(
    IRepository<DeclarationOfIntent> declarations,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeItalianVatDeclarationCommand, ItalianVatRevokedDeclarationDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatRevokedDeclarationDto> Handle(RevokeItalianVatDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatRevokedDeclarationDto> HandleCoreAsync(RevokeItalianVatDeclarationCommand command, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ItalianVatRefusals.DeclarationMissing();
        if (declaration.IsRevoked)
        {
            throw ItalianVatRefusals.AlreadyRevoked(declaration.ProtocolNumber);
        }

        var now = clock.UtcNow;
        declaration.Revoke(now, command.Reason);
        declarations.Update(declaration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ItalianVatRevokedDeclarationDto(declaration.Id, declaration.ProtocolNumber, LedgerDateFormat.Instant(now)!, declaration.RevocationReason);
    }
}
