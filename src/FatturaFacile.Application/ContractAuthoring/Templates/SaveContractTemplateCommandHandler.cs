// <copyright file="SaveContractTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Handles <see cref="SaveContractTemplateCommand"/>: the clauses must exist in the library and an active template only holds
/// approved clauses, whether they are sent now or were placed before.
/// </summary>
/// <param name="book">The template book.</param>
/// <param name="templates">The templates.</param>
/// <param name="entries">The clauses placed in the templates.</param>
/// <param name="clauses">The clauses of the library.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveContractTemplateCommandHandler(
    ContractTemplateBook book,
    IRepository<ContractTemplate> templates,
    IRepository<ContractTemplateClause> entries,
    IRepository<ContractClause> clauses,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveContractTemplateCommand, ContractTemplateDto>
{
    /// <inheritdoc/>
    public Task<ContractTemplateDto> Handle(SaveContractTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? VariablesJson(SaveContractTemplateCommand command) =>
        ContractTemplateBook.EncodeVariables(command.Variables.Value);

    private async Task<ContractTemplateDto> HandleCoreAsync(SaveContractTemplateCommand command, CancellationToken cancellationToken)
    {
        var template = command.Id is { } id ? await book.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var given = command.Clauses.Value;
        if (given is not null)
        {
            await RequireClausesAsync(given, cancellationToken).ConfigureAwait(false);
        }

        var status = command.Status.Value ?? template?.Status ?? ContractTemplateStatuses.Draft;
        if (string.Equals(status, ContractTemplateStatuses.Active, StringComparison.Ordinal))
        {
            var clauseIds = given is not null
                ? given.Select(c => c.ClauseId!.Value).ToList()
                : [.. await PlacedClauseIdsAsync(template, cancellationToken).ConfigureAwait(false)];
            await RequireApprovedAsync(clauseIds, cancellationToken).ConfigureAwait(false);
        }

        if (template is null)
        {
            template = new ContractTemplate(command.Name.Value!, command.ContractKind.Value, status, VariablesJson(command));
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            template.Revise(command.Name.Value, command.ContractKind.HasValue, command.ContractKind.Value, command.Status.Value, command.Variables.HasValue, VariablesJson(command));
            templates.Update(template);
        }

        if (given is not null)
        {
            await book.ReplaceClausesAsync(template, given, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await book.PresentAsync([template], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<IReadOnlyList<Guid>> PlacedClauseIdsAsync(ContractTemplate? template, CancellationToken cancellationToken)
    {
        if (template is null)
        {
            return [];
        }

        var templateId = template.Id;
        return [.. (await entries.ListAsync(e => e.TemplateId == templateId, cancellationToken).ConfigureAwait(false)).Select(e => e.ClauseId)];
    }

    private async Task RequireClausesAsync(IReadOnlyList<ContractTemplateClauseInput> given, CancellationToken cancellationToken)
    {
        var ids = given.Select(c => c.ClauseId!.Value).Distinct().ToList();
        var found = (await clauses.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToHashSet();
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        for (var index = 0; index < given.Count; index++)
        {
            if (!found.Contains(given[index].ClauseId!.Value))
            {
                var key = $"clauses.{index.ToString(CultureInfo.InvariantCulture)}.clause_id";
                errors[key] = [$"The selected {key.Replace('_', ' ')} is invalid."];
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private async Task RequireApprovedAsync(IReadOnlyList<Guid> clauseIds, CancellationToken cancellationToken)
    {
        var ids = clauseIds.Distinct().ToList();
        var unapproved = (await clauses.ListAsync(c => ids.Contains(c.Id) && c.Status != ContractClauseStatuses.Approved, cancellationToken).ConfigureAwait(false))
            .Select(c => c.Code)
            .Order(StringComparer.Ordinal)
            .ToList();
        if (unapproved.Count > 0)
        {
            throw ContractAuthoringErrors.TemplateUnapprovedClauses(string.Join(", ", unapproved));
        }
    }
}
