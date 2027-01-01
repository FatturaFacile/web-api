// <copyright file="DocumentRequirementHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The document requirements.</summary>
/// <param name="requirements">The requirements.</param>
/// <param name="tenants">The current tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DocumentRequirementHandlers(IRepository<SupplierDocumentRequirement> requirements, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<ListDocumentRequirementsQuery, IReadOnlyList<DocumentRequirementDto>>,
      IRequestHandler<SaveDocumentRequirementCommand, DocumentRequirementDto>,
      IRequestHandler<SeedDocumentRequirementsCommand, IReadOnlyList<DocumentRequirementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DocumentRequirementDto>> Handle(ListDocumentRequirementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DocumentRequirementDto> Handle(SaveDocumentRequirementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<DocumentRequirementDto>> Handle(SeedDocumentRequirementsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool AppliesTo(SupplierDocumentRequirement requirement, string? country) =>
        country is null || requirement.Country is null || string.Equals(requirement.Country, country, StringComparison.OrdinalIgnoreCase);

    private static void Apply(SupplierDocumentRequirement requirement, DocumentRequirementInput input)
    {
        requirement.Name = input.Name ?? requirement.Name;
        requirement.Country = input.HasCountry ? input.Country : requirement.Country;
        requirement.IsMandatory = input.IsMandatory ?? requirement.IsMandatory;
        requirement.RequiresExpiry = input.RequiresExpiry ?? requirement.RequiresExpiry;
        requirement.ValidityDays = input.HasValidityDays ? input.ValidityDays : requirement.ValidityDays;
        requirement.AlertDays = input.AlertDays ?? requirement.AlertDays;
        requirement.IsActive = input.IsActive ?? requirement.IsActive;
        requirement.SortOrder = input.SortOrder ?? requirement.SortOrder;
        requirement.Criticality = input.Criticality ?? requirement.Criticality;
        requirement.SupplierCategoryId = input.HasSupplierCategoryId ? input.SupplierCategoryId : requirement.SupplierCategoryId;
        requirement.LegalReference = input.HasLegalReference ? input.LegalReference : requirement.LegalReference;
        requirement.IssuingAuthority = input.HasIssuingAuthority ? input.IssuingAuthority : requirement.IssuingAuthority;
    }

    private async Task<IReadOnlyList<DocumentRequirementDto>> HandleCoreAsync(ListDocumentRequirementsQuery request, CancellationToken cancellationToken)
    {
        var rows = await requirements.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var selected = rows
            .Where(r => (!request.ActiveOnly || r.IsActive) && AppliesTo(r, request.Country))
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.Code, StringComparer.Ordinal)
            .Select(SupplierOnboardingReader.ToRequirementDto);
        return [.. selected];
    }

    private async Task<DocumentRequirementDto> HandleCoreAsync(SaveDocumentRequirementCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        SupplierDocumentRequirement requirement;
        if (request.Id is { } id)
        {
            requirement = await requirements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("requirement");
        }
        else
        {
            requirement = new SupplierDocumentRequirement { IsMandatory = true, AlertDays = 30, IsActive = true, Criticality = "medium" };
            requirement.AssignTenant(tenants.TenantId);
        }

        var code = input.Code ?? requirement.Code;
        var ownId = requirement.Id;
        if (await requirements.AnyAsync(r => r.Code == code && r.Id != ownId, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("code_taken", "code", "The code is already used.");
        }

        requirement.Code = code;
        Apply(requirement, input);
        if (request.Id is null)
        {
            await requirements.AddAsync(requirement, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            requirements.Update(requirement);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierOnboardingReader.ToRequirementDto(requirement);
    }

    private async Task<IReadOnlyList<DocumentRequirementDto>> HandleCoreAsync(SeedDocumentRequirementsCommand request, CancellationToken cancellationToken)
    {
        var existing = await requirements.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var codes = existing.Select(r => r.Code).ToHashSet(StringComparer.Ordinal);
        var added = new List<DocumentRequirementDto>();
        var countries = string.IsNullOrEmpty(request.Country) ? (string[])["IT", "CH"] : [request.Country];
        var position = 0;
        foreach (var template in SupplierDocumentCatalogue.All)
        {
            position += 10;
            if (codes.Contains(template.Code) || (template.Country is not null && !countries.Contains(template.Country, StringComparer.Ordinal)))
            {
                continue;
            }

            var requirement = new SupplierDocumentRequirement
            {
                Code = template.Code,
                Name = template.Name,
                Country = template.Country,
                IsMandatory = template.IsMandatory,
                RequiresExpiry = template.RequiresExpiry,
                ValidityDays = template.ValidityDays,
                AlertDays = template.AlertThresholds[0],
                IsActive = true,
                SortOrder = position,
                Criticality = string.Equals(template.Criticality, SupplierDocumentCatalogue.Blocking, StringComparison.Ordinal) ? "high" : "medium",
                LegalReference = template.LegalReference,
                IssuingAuthority = template.IssuingAuthority,
            };
            requirement.AssignTenant(tenants.TenantId);
            await requirements.AddAsync(requirement, cancellationToken).ConfigureAwait(false);
            added.Add(SupplierOnboardingReader.ToRequirementDto(requirement));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return added;
    }
}
