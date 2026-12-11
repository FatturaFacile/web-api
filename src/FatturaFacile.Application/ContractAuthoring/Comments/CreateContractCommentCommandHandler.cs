// <copyright file="CreateContractCommentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Comments;

/// <summary>
/// Handles <see cref="CreateContractCommentCommand"/>: the version must exist in the company; the author is the current user.
/// </summary>
/// <param name="versions">The document versions.</param>
/// <param name="comments">The review comments.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractCommentCommandHandler(
    IRepository<ContractDocumentVersion> versions,
    IRepository<ContractComment> comments,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateContractCommentCommand, ContractCommentDto>
{
    /// <inheritdoc/>
    public Task<ContractCommentDto> Handle(CreateContractCommentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractCommentDto> HandleCoreAsync(CreateContractCommentCommand command, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(command.VersionId, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.VersionNotFound();
        var comment = new ContractComment(version.Id, currentUser.UserId, command.LineNumber, command.Body!);
        await comments.AddAsync(comment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentComment(comment);
    }
}
