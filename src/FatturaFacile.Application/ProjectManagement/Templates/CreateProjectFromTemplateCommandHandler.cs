// <copyright file="CreateProjectFromTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Handles <see cref="CreateProjectFromTemplateCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="templates">The templates.</param>
/// <param name="validator">The project rules.</param>
/// <param name="factory">The project factory.</param>
/// <param name="instantiator">The WBS builder.</param>
/// <param name="book">The project book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateProjectFromTemplateCommandHandler(
    PrjAccess access,
    IRepository<PrjTemplate> templates,
    IValidator<CreateProjectCommand> validator,
    ProjectFactory factory,
    TemplateInstantiator instantiator,
    ProjectBook book,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateProjectFromTemplateCommand, ProjectDto>
{
    /// <inheritdoc/>
    public Task<ProjectDto> Handle(CreateProjectFromTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreateProjectCommand> CompleteAsync(CreateProjectCommand sent, PrjTemplate template, TemplateStructure structure, CancellationToken cancellationToken)
    {
        var command = sent with
        {
            Name = sent.Name.Value is null ? new Optional<string?>(template.Name) : sent.Name,
            Description = sent.Description.Value is null ? new Optional<string?>(template.Description) : sent.Description,
            ContractValue = sent.ContractValue.Value is null ? new Optional<decimal?>(0m) : sent.ContractValue,
        };
        if (command.PlannedEndDate.Value is null && command.PlannedStartDate.Value is { } start)
        {
            command = command with { PlannedEndDate = new Optional<DateOnly?>(TemplateStructures.End(structure.Nodes!, start)) };
        }

        var result = await validator.ValidateAsync(command, cancellationToken).ConfigureAwait(false);
        return result.IsValid
            ? command
            : throw new RequestValidationException(result.Errors
                .GroupBy(e => Behaviors.FieldNames.ToSnakeCase(e.PropertyName), StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)[.. g.Select(e => e.ErrorMessage)], StringComparer.Ordinal));
    }

    private async Task<ProjectDto> HandleCoreAsync(CreateProjectFromTemplateCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var template = request.TemplateId is { } id
            ? await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            : null;
        if (template is not { IsActive: true })
        {
            throw PrjErrors.TemplateInvalid();
        }

        var structure = TemplateStructures.Parse(template.Structure)!;
        var command = await CompleteAsync(request.Project, template, structure, cancellationToken).ConfigureAwait(false);
        var project = await factory.AddAsync(command, cancellationToken).ConfigureAwait(false);
        await instantiator.AddAsync(project, structure, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
