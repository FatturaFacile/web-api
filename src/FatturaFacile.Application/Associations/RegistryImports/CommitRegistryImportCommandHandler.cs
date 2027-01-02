// <copyright file="CommitRegistryImportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Members;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>Applies the rows of an import through the same commands the registry screen uses, all or nothing.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="batches">The imports.</param>
/// <param name="registryTypes">The registry types.</param>
/// <param name="assignments">The types people hold.</param>
/// <param name="duplicates">The duplicate detector.</param>
/// <param name="sender">The mediator.</param>
/// <param name="protector">The protector of personal data.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CommitRegistryImportCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationImportBatch> batches,
    IRepository<AssociationRegistryType> registryTypes,
    IRepository<AssociationRegistryAssignment> assignments,
    RegistryDuplicateDetector duplicates,
    ISender sender,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CommitRegistryImportCommand, RegistryImportResultDto>
{
    private enum Outcome
    {
        Created = 0,
        Updated = 1,
        Skipped = 2,
    }

    /// <inheritdoc/>
    public Task<RegistryImportResultDto> Handle(CommitRegistryImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Value(IReadOnlyDictionary<string, string> data, string key) =>
        data.TryGetValue(key, out var value) && value.Length > 0 ? value : null;

    private static MemberFields Fields(IReadOnlyDictionary<string, string> data) => new(
        FirstName: Value(data, "first_name"),
        LastName: Value(data, "last_name"),
        Email: Value(data, "email"),
        Phone: Value(data, "phone"),
        BirthDate: Value(data, "birth_date"),
        BirthPlace: Value(data, "birth_place"),
        Gender: Value(data, "gender"),
        TaxCode: Value(data, "tax_code"));

    private async Task<RegistryImportResultDto> HandleCoreAsync(CommitRegistryImportCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var batch = await batches.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Import not found.");
        if (!string.Equals(batch.Status, RegistryImportRules.Preview, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("associations.import_already_committed", "This import has already been applied.");
        }

        var update = string.Equals(request.OnDuplicate, RegistryImportRules.Update, StringComparison.Ordinal);
        var rows = RegistryImportMapping.Rows(batch, protector);
        var types = (await registryTypes.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Code, t => t.Id, StringComparer.Ordinal);
        var outcomes = new List<Outcome>(rows.Count);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            // The status is a concurrency token: a second confirmation of the same preview is refused on this save.
            batch.Status = RegistryImportRules.Committed;
            batch.CommittedAt = timeProvider.GetUtcNow().UtcDateTime;
            batch.RowsProtected = null;
            batches.Update(batch);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            foreach (var row in rows)
            {
                outcomes.Add(await ApplyAsync(row, update, types, cancellationToken).ConfigureAwait(false));
            }

            var result = new RegistryImportResultDto(
                outcomes.Count(o => o == Outcome.Created),
                outcomes.Count(o => o == Outcome.Updated),
                outcomes.Count(o => o == Outcome.Skipped));

            // The personal data of the file has served its purpose: only the counts stay.
            batch.SummaryJson = JsonSerializer.Serialize(RegistryImportMapping.Summary(batch) with { Result = result });
            batches.Update(batch);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return result;
        }
    }

    private async Task<Outcome> ApplyAsync(RegistryImportRowDto row, bool update, Dictionary<string, Guid> types, CancellationToken cancellationToken)
    {
        if (row.Errors.Count > 0)
        {
            return Outcome.Skipped;
        }

        Guid? typeId = Value(row.Data, "registry_type") is { } code && types.TryGetValue(code, out var found) ? found : null;

        // The preview may be old, and earlier rows of this file are in the registry now.
        var current = await duplicates.FindAsync(row.Data, cancellationToken).ConfigureAwait(false);
        if (current?.MemberId is not { } memberId)
        {
            if (row.Duplicate is not null && !update)
            {
                return Outcome.Skipped;
            }

            var member = await sender.Send(new SaveMemberCommand(Id: null, Fields(row.Data)), cancellationToken).ConfigureAwait(false);
            await AssignAsync(member.Id, typeId, cancellationToken).ConfigureAwait(false);
            return Outcome.Created;
        }

        if (!update)
        {
            return Outcome.Skipped;
        }

        _ = await sender.Send(new SaveMemberCommand(memberId, Fields(row.Data)), cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var held = await assignments.ListAsync(a => a.MemberId == memberId && a.RegistryTypeId == typeId, cancellationToken).ConfigureAwait(false);
        if (!held.Any(a => a.ValidFrom <= today && !(a.ValidTo < today)))
        {
            await AssignAsync(memberId, typeId, cancellationToken).ConfigureAwait(false);
        }

        return Outcome.Updated;
    }

    private async Task AssignAsync(Guid memberId, Guid? typeId, CancellationToken cancellationToken)
    {
        if (typeId is { } type)
        {
            _ = await sender.Send(new AssignRegistryTypeCommand(memberId, new RegistryTypeAssignmentFields(type.ToString(), YearId: null, ValidFrom: null, ValidTo: null, Notes: null)), cancellationToken).ConfigureAwait(false);
        }
    }
}
