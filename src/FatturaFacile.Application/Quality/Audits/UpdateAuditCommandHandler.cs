// <copyright file="UpdateAuditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="UpdateAuditCommand"/>.</summary>
/// <param name="book">The audits.</param>
/// <param name="audits">The audit repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateAuditCommandHandler(AuditBook book, IRepository<QualityAudit> audits, IUnitOfWork unitOfWork) : IRequestHandler<UpdateAuditCommand, AuditDto>
{
    /// <inheritdoc/>
    public Task<AuditDto> Handle(UpdateAuditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditDto> HandleCoreAsync(UpdateAuditCommand request, CancellationToken cancellationToken)
    {

        var audit = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(audit.Status, QualityVocabulary.Planned, StringComparison.Ordinal))
        {
            throw QualityErrors.AuditOnlyPlanned(audit.Status);
        }

        audit.Title = request.Title.HasValue ? request.Title.Value! : audit.Title;
        audit.Scope = request.Scope.HasValue ? request.Scope.Value : audit.Scope;
        audit.AuditType = request.AuditType.HasValue ? request.AuditType.Value! : audit.AuditType;
        audit.PlannedDate = request.PlannedDate.HasValue ? request.PlannedDate.Value!.Value : audit.PlannedDate;
        audit.LeadAuditorId = request.LeadAuditorId.HasValue ? request.LeadAuditorId.Value : audit.LeadAuditorId;
        audit.Auditee = request.Auditee.HasValue ? request.Auditee.Value : audit.Auditee;
        audits.Update(audit);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(audit, cancellationToken).ConfigureAwait(false);
    }
}
