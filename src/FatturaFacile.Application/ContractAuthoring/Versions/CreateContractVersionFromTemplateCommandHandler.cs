// <copyright file="CreateContractVersionFromTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Immutable;
using System.Text.Json;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Handles <see cref="CreateContractVersionFromTemplateCommand"/>: a template made for the other kind of contract is refused,
/// the stored version remembers the template and the values it was given.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="templates">The templates.</param>
/// <param name="assembler">The template assembler.</param>
/// <param name="book">The numbered versions of the contract texts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractVersionFromTemplateCommandHandler(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractTemplate> templates,
    ContractTemplateAssembler assembler,
    ContractVersionBook book,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateContractVersionFromTemplateCommand, ContractDocumentVersionDto>
{
    /// <inheritdoc/>
    public Task<ContractDocumentVersionDto> Handle(CreateContractVersionFromTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.GetRawText(),
        JsonValueKind.True => "1",
        JsonValueKind.False => string.Empty,
        JsonValueKind.Null => null,
        JsonValueKind.Object => null,
        JsonValueKind.Array => null,
        JsonValueKind.Undefined => null,
        _ => null,
    };

    private async Task<ContractDocumentVersionDto> HandleCoreAsync(CreateContractVersionFromTemplateCommand command, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var template = await templates.GetByIdAsync(command.TemplateId!.Value, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.TemplateNotFound();
        if (template.ContractKind is not null && !string.Equals(template.ContractKind, command.Kind, StringComparison.Ordinal))
        {
            throw ContractAuthoringErrors.TemplateWrongKind(template.ContractKind);
        }

        var given = command.Variables ?? ImmutableDictionary<string, JsonElement>.Empty;
        var values = given.ToDictionary(pair => pair.Key, pair => Text(pair.Value), StringComparer.Ordinal);
        IReadOnlyCollection<Guid> include = command.IncludeOptional ?? [];
        var ranks = command.FallbackRanks ?? ImmutableDictionary<Guid, int>.Empty;
        var body = await assembler.AssembleAsync(template, values, include, ranks, cancellationToken).ConfigureAwait(false);
        var version = await book.AddAsync(new ContractVersionDraft(command.Kind, command.ContractId, body, ContractDocumentVersion.TemplateSource, TemplateId: template.Id, Variables: JsonSerializer.Serialize(given)), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentVersion(version);
    }
}
