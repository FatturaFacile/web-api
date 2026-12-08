// <copyright file="CreateItalianVatSectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Handles <see cref="CreateItalianVatSectionCommand"/>: the standard sectionals are created first, the code is stored
/// upper-case and must be unique in the tenant.
/// </summary>
/// <param name="provider">The sectional provider.</param>
/// <param name="sections">The sectional repository.</param>
/// <param name="store">The register store.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateItalianVatSectionCommandHandler(
    ItalianVatSectionProvider provider,
    IRepository<ItalianVatSection> sections,
    IItalianVatRegisterStore store,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateItalianVatSectionCommand, ItalianVatSectionDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatSectionDto> Handle(CreateItalianVatSectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatSectionDto> HandleCoreAsync(CreateItalianVatSectionCommand command, CancellationToken cancellationToken)
    {
        await provider.EnsureDefaultsAsync(cancellationToken).ConfigureAwait(false);
        var code = command.Code!.Trim().ToUpperInvariant();
        if (await store.SectionCodeTakenAsync(code, cancellationToken).ConfigureAwait(false))
        {
            throw ItalianVatRefusals.Refuse("code", "The code has already been taken.");
        }

        var section = new ItalianVatSection(command.RegisterType!, code, command.DocumentKind);
        section.Revise(command.Name!, command.IsActive ?? true);
        await sections.AddAsync(section, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItalianVatSectionDto>(section);
    }
}
