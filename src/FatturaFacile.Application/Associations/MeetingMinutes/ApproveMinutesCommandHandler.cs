// <copyright file="ApproveMinutesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Handles <see cref="ApproveMinutesCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="protector">The field protection.</param>
/// <param name="sequence">The numbering.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveMinutesCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMinutes> minutes,
    ISecretProtector protector,
    IDocumentSequence sequence,
    ICurrentUserService currentUser,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveMinutesCommand, MinutesDto>
{
    /// <inheritdoc/>
    public Task<MinutesDto> Handle(ApproveMinutesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MinutesDto> HandleCoreAsync(ApproveMinutesCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var found = await MinutesRules.RequireAsync(minutes, request.Id, cancellationToken).ConfigureAwait(false);
            MinutesRules.EnsureDraft(found);
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var number = await sequence.NextAsync("association_minutes", now.Year, cancellationToken).ConfigureAwait(false);
            var body = protector.Unprotect(found.BodyProtected);
            found.Status = MinutesRules.Approved;
            found.FiscalYear = now.Year;
            found.SequentialNumber = number.SequentialNumber;
            found.Number = MinutesRules.Number(now.Year, number.SequentialNumber);
            found.ContentHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(found.Title + "\n" + body)));
            found.ApprovedAt = now;
            found.ApprovedBy = currentUser.UserId;
            minutes.Update(found);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return MinutesRules.ToDto(found, protector);
        }
    }
}
