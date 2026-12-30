// <copyright file="GetEnrolmentFormQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Handles <see cref="GetEnrolmentFormQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="forms">The forms.</param>
/// <param name="documents">The documents.</param>
public sealed class GetEnrolmentFormQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentForm> forms,
    IRepository<AssociationEnrolmentFormDocument> documents)
    : IRequestHandler<GetEnrolmentFormQuery, EnrolmentFormDto>
{
    /// <inheritdoc/>
    public Task<EnrolmentFormDto> Handle(GetEnrolmentFormQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnrolmentFormDto> HandleCoreAsync(GetEnrolmentFormQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var form = await forms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Enrolment form not found.");
        var rows = await documents.ListAsync(d => d.FormId == form.Id, cancellationToken).ConfigureAwait(false);
        return EnrolmentFormMapping.ToDto(form) with { Documents = EnrolmentFormMapping.ToDtos(rows) };
    }
}
