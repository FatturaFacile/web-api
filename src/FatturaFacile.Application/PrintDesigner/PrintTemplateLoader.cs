// <copyright file="PrintTemplateLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Loads a template of the company or a system template with its zones and versions.</summary>
/// <param name="templates">The templates.</param>
/// <param name="zones">The protected zones.</param>
/// <param name="versions">The versions.</param>
public sealed class PrintTemplateLoader(IRepository<PrintDocumentTemplate> templates, IRepository<ProtectedRegulatoryZone> zones, IRepository<PrintDocumentTemplateVersion> versions)
{
    /// <summary>Finds a template.</summary>
    /// <param name="id">The identifier of the template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template found.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The template does not exist or belongs to another company.</exception>
    public async Task<PrintDocumentTemplate> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PrintDesignerErrors.TemplateNotFound();

    /// <summary>Finds a template that the company can change, not a system template.</summary>
    /// <param name="id">The identifier of the template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template found.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The template is a system template.</exception>
    public async Task<PrintDocumentTemplate> FindEditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var template = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        return template.IsReadOnly ? throw PrintDesignerErrors.SystemTemplateReadOnly() : template;
    }

    /// <summary>Loads the zones and the versions of a template.</summary>
    /// <param name="template">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template with its zones and versions.</returns>
    public Task<PrintTemplateState> StateAsync(PrintDocumentTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        return StateCoreAsync(template, cancellationToken);
    }

    private async Task<PrintTemplateState> StateCoreAsync(PrintDocumentTemplate template, CancellationToken cancellationToken)
    {
        var id = template.Id;
        var templateZones = await zones.ListAsync(z => z.TemplateId == id, cancellationToken).ConfigureAwait(false);
        var templateVersions = await versions.ListAsync(v => v.TemplateId == id, cancellationToken).ConfigureAwait(false);
        return new PrintTemplateState(template, templateZones, templateVersions);
    }
}
