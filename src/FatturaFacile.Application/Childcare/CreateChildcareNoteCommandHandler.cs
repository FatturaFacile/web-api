// <copyright file="CreateChildcareNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Records a note.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="days">The day reader.</param>
/// <param name="notes">The notes.</param>
/// <param name="presenter">The note presenter.</param>
/// <param name="protector">The field protection.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateChildcareNoteCommandHandler(
    ChildcareAccessGate gate,
    ChildcareDayReader days,
    IRepository<ChildcareNote> notes,
    ChildcareNotePresenter presenter,
    ISecretProtector protector,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateChildcareNoteCommand, ChildcareNoteDto>
{
    /// <inheritdoc/>
    public Task<ChildcareNoteDto> Handle(CreateChildcareNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareNoteDto> HandleCoreAsync(CreateChildcareNoteCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var child = await days.RequireReferencedChildAsync(request.ChildId!.Value, cancellationToken).ConfigureAwait(false);
        var note = new ChildcareNote
        {
            ChildId = child.Id,
            Date = request.Date!.Value,
            Category = request.Category!,
            BodyProtected = protector.Protect(request.Body!.Trim()),
            VisibleToFamily = request.VisibleToFamily ?? false,
            AuthorId = currentUser.UserId,
        };
        await notes.AddAsync(note, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var records = await presenter.PresentAsync([note], cancellationToken).ConfigureAwait(false);
        return records[0];
    }
}
