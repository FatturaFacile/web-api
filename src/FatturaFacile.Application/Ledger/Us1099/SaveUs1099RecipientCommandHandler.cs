// <copyright file="SaveUs1099RecipientCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Handles <see cref="SaveUs1099RecipientCommand"/>: needs accounting access (Laravel policy "manageSettings"). The taxpayer
/// identification number is stored protected next to its last four digits; an update changes only the fields that were sent, and the
/// state is stored in upper case.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="recipients">The recipient repository.</param>
/// <param name="protector">The protector of the taxpayer identification number.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveUs1099RecipientCommandHandler(LedgerAccountingAccess access, IRepository<Us1099Recipient> recipients, ISecretProtector protector, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveUs1099RecipientCommand, Us1099RecipientDto>
{
    /// <inheritdoc/>
    public Task<Us1099RecipientDto> Handle(SaveUs1099RecipientCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Us1099RecipientDto> HandleCoreAsync(SaveUs1099RecipientCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        Us1099Recipient recipient;
        if (command.Id is { } id)
        {
            recipient = await recipients.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw Us1099Errors.RecipientMissing();
            recipients.Update(recipient);
        }
        else
        {
            recipient = new Us1099Recipient(command.Name.Value!);
            recipient.LinkContact(command.ContactId.Value);
            await recipients.AddAsync(recipient, cancellationToken).ConfigureAwait(false);
        }

        Apply(recipient, command);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Us1099RecipientDto.From(recipient);
    }

    private void Apply(Us1099Recipient recipient, SaveUs1099RecipientCommand command)
    {
        recipient.Revise(
            command.Name.Or(recipient.Name) ?? recipient.Name,
            command.BusinessName.Or(recipient.BusinessName),
            command.TinType.Or(recipient.TinType) ?? recipient.TinType,
            command.DefaultForm.Or(recipient.DefaultForm) ?? recipient.DefaultForm,
            command.IsExempt.Or(recipient.IsExempt) ?? recipient.IsExempt,
            command.W9ReceivedOn.Or(recipient.W9ReceivedOn));
        recipient.Relocate(
            command.AddressLine.Or(recipient.AddressLine),
            command.City.Or(recipient.City),
            command.State.Or(recipient.State),
            command.Zip.Or(recipient.Zip));
        if (command.Tin.HasValue)
        {
            recipient.SetTin(command.Tin.Value, protector.Protect);
        }
    }
}
