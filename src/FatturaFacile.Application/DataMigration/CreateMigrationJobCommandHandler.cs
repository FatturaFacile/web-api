// <copyright file="CreateMigrationJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="CreateMigrationJobCommand"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="rows">The staged rows.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="companies">The companies.</param>
/// <param name="mappings">The column detection.</param>
/// <param name="translator">The translator.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="company">The company scope.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Every collaborator is needed once.")]
public sealed class CreateMigrationJobCommandHandler(
    IRepository<MigrationJob> jobs,
    IRepository<MigrationStagingRow> rows,
    IRepository<Tenant> tenants,
    IRepository<Company> companies,
    MigrationMappingService mappings,
    ITranslator translator,
    ITenantProvider tenant,
    ICompanyBranchProvider company,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateMigrationJobCommand, MigrationJobDto>
{
    /// <inheritdoc/>
    public Task<MigrationJobDto> Handle(CreateMigrationJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RequestValidationException> RefusalAsync(string field, string code, CancellationToken cancellationToken) =>
        RequestValidationException.ForField(
            field,
            await translator.TranslateAsync("data_migration.errors." + code, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? code);

    private async Task<HashSet<string>> OwnTaxIdsAsync(CancellationToken cancellationToken)
    {
        var values = new List<string?>();
        var current = tenant.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        values.Add(current?.VatNumber);
        foreach (var owned in await companies.ListAsync(c => c.TenantId == tenant.TenantId, cancellationToken).ConfigureAwait(false))
        {
            values.Add(owned.VatNumber);
            values.Add(owned.TaxCode);
        }

        return values.Select(Contact.NormalizeIdentifier)
            .OfType<string>()
            .Select(v => v.StartsWith("IT", StringComparison.Ordinal) && v.Length == 13 ? v[2..] : v)
            .ToHashSet(StringComparer.Ordinal);
    }

    private async Task<MigrationJobDto> HandleCoreAsync(CreateMigrationJobCommand request, CancellationToken cancellationToken)
    {
        // The job belongs to the active company; naming another one would detach it from its records.
        if (request.LegalEntityId is { } wanted && wanted != company.ActiveCompanyId)
        {
            throw await RefusalAsync("legal_entity_id", "company_mismatch", cancellationToken).ConfigureAwait(false);
        }

        var source = MigrationSources.Find(request.SourceSystem)!;
        var name = Path.GetFileName(request.FileName ?? string.Empty);
        var extension = Path.GetExtension(name).TrimStart('.').ToUpperInvariant() switch
        {
            "CSV" => "csv",
            "TXT" => "txt",
            "XLSX" => "xlsx",
            "XML" => "xml",
            "ZIP" => "zip",
            _ => null,
        };
        if (extension is null || !source.Extensions.Contains(extension, StringComparer.Ordinal))
        {
            throw await RefusalAsync("file", "unsupported_file", cancellationToken).ConfigureAwait(false);
        }

        var targets = request.TargetEntities.Distinct(StringComparer.Ordinal).ToList();
        MigrationParsedFile parsed;
        try
        {
            parsed = MigrationFileReader.Read(request.Content!.Value.ToArray(), extension, targets, await OwnTaxIdsAsync(cancellationToken).ConfigureAwait(false));
        }
        catch (MigrationFileException exception)
        {
            throw await RefusalAsync("file", exception.Message, cancellationToken).ConfigureAwait(false);
        }

        var metadata = new MigrationMetadata
        {
            FileName = name.Length > 255 ? name[^255..] : name,
            Extension = extension,
        };
        foreach (var (entity, headers) in parsed.HeadersByEntity)
        {
            metadata.HeadersByEntity[entity] = [.. headers];
        }

        foreach (var skipped in parsed.SkippedDocuments)
        {
            metadata.SkippedDocuments.Add(skipped);
        }

        var samples = parsed.Rows.GroupBy(r => r.EntityType, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Take(MigrationMappingService.SampleRows).Select(r => r.Values).ToList(), StringComparer.Ordinal);
        await mappings.DetectAsync(metadata, source, samples, request.TemplateId, cancellationToken).ConfigureAwait(false);

        var job = new MigrationJob
        {
            UserId = currentUser.UserId,
            SourceSystem = source.Code,
            TargetEntitiesJson = MigrationJson.Serialize(targets),
            TotalRows = parsed.Rows.Count,
            MetadataJson = MigrationJson.Serialize(metadata),
        };
        job.AssignCompany(company.ActiveCompanyId);
        await jobs.AddAsync(job, cancellationToken).ConfigureAwait(false);
        var index = 0;
        foreach (var row in parsed.Rows)
        {
            await rows.AddAsync(
                new MigrationStagingRow
                {
                    MigrationJobId = job.Id,
                    RowIndex = ++index,
                    EntityType = row.EntityType,
                    SourceRecordIdentifier = row.Identifier,
                    RawJson = MigrationJson.Serialize(row.Values),
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MigrationJobDto>(job);
    }
}
