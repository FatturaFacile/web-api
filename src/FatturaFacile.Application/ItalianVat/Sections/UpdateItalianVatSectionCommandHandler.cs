// <copyright file="UpdateItalianVatSectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Handles <see cref="UpdateItalianVatSectionCommand"/>.
/// </summary>
/// <param name="provider">The sectional provider.</param>
/// <param name="sections">The sectional repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateItalianVatSectionCommandHandler(
    ItalianVatSectionProvider provider,
    IRepository<ItalianVatSection> sections,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateItalianVatSectionCommand, ItalianVatSectionDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatSectionDto> Handle(UpdateItalianVatSectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatSectionDto> HandleCoreAsync(UpdateItalianVatSectionCommand command, CancellationToken cancellationToken)
    {
        var section = await provider.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        section.Revise(command.Name.Or(section.Name) ?? section.Name, command.IsActive.Or(section.IsActive) ?? section.IsActive);
        sections.Update(section);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItalianVatSectionDto>(section);
    }
}
