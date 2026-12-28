// <copyright file="GetPublicEnrolmentFormQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Handles <see cref="GetPublicEnrolmentFormQuery"/>.</summary>
/// <param name="resolver">The form resolver.</param>
/// <param name="documents">The documents.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class GetPublicEnrolmentFormQueryHandler(
    EnrolmentFormResolver resolver,
    IRepository<AssociationEnrolmentFormDocument> documents,
    TimeProvider timeProvider)
    : IRequestHandler<GetPublicEnrolmentFormQuery, PublicEnrolmentFormDto>
{
    /// <inheritdoc/>
    public Task<PublicEnrolmentFormDto> Handle(GetPublicEnrolmentFormQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicEnrolmentFormDto> HandleCoreAsync(GetPublicEnrolmentFormQuery request, CancellationToken cancellationToken)
    {
        var (form, tenant) = await resolver.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var rows = await documents.ListAsync(d => d.FormId == form.Id, cancellationToken).ConfigureAwait(false);
        return new PublicEnrolmentFormDto(
            tenant.Name,
            form.Title,
            form.Description,
            EnrolmentFormRules.IsOpen(form, timeProvider.GetUtcNow().UtcDateTime),
            EnrolmentFormRules.Fields(form),
            [.. rows.OrderBy(d => d.SortOrder).Select(d => new PublicFormDocumentDto(d.Id, d.Title, d.Mode, d.Path is not null))]);
    }
}
