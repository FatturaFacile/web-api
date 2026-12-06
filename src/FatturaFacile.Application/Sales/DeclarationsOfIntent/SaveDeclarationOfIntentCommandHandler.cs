// <copyright file="SaveDeclarationOfIntentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Handles <see cref="SaveDeclarationOfIntentCommand"/> (Laravel "DeclarationOfIntentController::store" and "update"): the
/// declaration is written whole; a rewrite cannot lower the ceiling below the amount already consumed.
/// </summary>
/// <param name="declarations">The declaration repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveDeclarationOfIntentCommandHandler(
    IRepository<DeclarationOfIntent> declarations,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveDeclarationOfIntentCommand, DeclarationOfIntentDto>
{
    /// <inheritdoc/>
    public Task<DeclarationOfIntentDto> Handle(SaveDeclarationOfIntentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeclarationOfIntentDto> HandleCoreAsync(SaveDeclarationOfIntentCommand command, CancellationToken cancellationToken)
    {
        var direction = command.Direction.IsFilled() ? command.Direction.Value! : DeclarationDirections.Received;
        var notes = string.IsNullOrWhiteSpace(command.Notes.Value) ? null : command.Notes.Value;
        var terms = new DeclarationTerms(
            command.ContactId.Value!.Value,
            direction,
            command.ProtocolNumber.Value!,
            command.ReceiptDate.Value!.Value,
            command.Year.Value!.Value,
            command.PlafondAmount.Value!.Value,
            command.ValidFrom.Value!.Value,
            command.ValidTo.Value!.Value,
            notes);
        DeclarationOfIntent declaration;
        if (command.Id is { } id)
        {
            declaration = await declarations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(DeclarationOfIntent), id);
            declaration.Describe(terms);
            declarations.Update(declaration);
        }
        else
        {
            declaration = new DeclarationOfIntent(terms);
            declaration.AssignTenant(tenants.TenantId);
            await declarations.AddAsync(declaration, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DeclarationOfIntentDto>(declaration);
    }
}
