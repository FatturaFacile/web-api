// <copyright file="GenerateRmaLabelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Handles <see cref="GenerateRmaLabelCommand"/> (Laravel "GenerateReturnLabelHandler"): books the waybill of an approved return and
/// moves it to in transit.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="labels">The issuer of return labels.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateRmaLabelCommandHandler(
    RmaAuthorizationReader reader,
    RmaLabelIssuer labels,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<GenerateRmaLabelCommand, RmaAuthorizationDto>
{
    /// <inheritdoc/>
    public Task<RmaAuthorizationDto> Handle(GenerateRmaLabelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaAuthorizationDto> HandleCoreAsync(GenerateRmaLabelCommand command, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await labels.IssueAsync(rma, command.CarrierCode.Value!, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
