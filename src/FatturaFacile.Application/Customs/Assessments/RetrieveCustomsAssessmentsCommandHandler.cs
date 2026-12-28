// <copyright file="RetrieveCustomsAssessmentsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>
/// Handles <see cref="RetrieveCustomsAssessmentsCommand"/>: a decision that fails stays on the run as an error and does
/// not stop the others.
/// </summary>
/// <param name="runs">The runs.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="settings">The customs settings.</param>
/// <param name="source">The channel.</param>
/// <param name="archive">The archive.</param>
/// <param name="presenter">The presentation.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RetrieveCustomsAssessmentsCommandHandler(
    IRepository<CustomsRetrievalRun> runs,
    IRepository<CustomsAssessmentDecision> decisions,
    IRepository<CustomsSettings> settings,
    ICustomsAssessmentSource source,
    CustomsAssessmentArchive archive,
    CustomsAssessmentPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RetrieveCustomsAssessmentsCommand, CustomsRetrievalRunDto>
{
    /// <inheritdoc/>
    public Task<CustomsRetrievalRunDto> Handle(RetrieveCustomsAssessmentsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsRetrievalRunDto> HandleCoreAsync(RetrieveCustomsAssessmentsCommand request, CancellationToken cancellationToken)
    {
        var setup = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var run = new CustomsRetrievalRun
        {
            Gateway = setup?.Channel ?? CustomsChannels.Local,
            DateFrom = request.DateFrom.Value!.Value,
            DateTo = request.DateTo.Value!.Value,
            StartedAt = clock.UtcNow,
        };
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var errors = new List<CustomsRetrievalError>();
        try
        {
            var references = await source.ListAsync(run.Gateway, run.DateFrom, run.DateTo, cancellationToken).ConfigureAwait(false);
            run.ListedCount = references.Count;
            foreach (var reference in references)
            {
                await RetrieveAsync(run, reference, errors, cancellationToken).ConfigureAwait(false);
            }

            run.Status = errors.Count == 0 ? CustomsRetrievalStatuses.Completed : CustomsRetrievalStatuses.Partial;
        }
        catch (DomainException refusal)
        {
            errors.Add(new CustomsRetrievalError(Reference: null, refusal.Message));
            run.Status = CustomsRetrievalStatuses.Failed;
        }

        run.FailedCount = errors.Count;
        run.Errors = errors.Count == 0 ? null : JsonSerializer.Serialize(errors);
        run.FinishedAt = clock.UtcNow;
        runs.Update(run);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(run);
    }

    private async Task RetrieveAsync(CustomsRetrievalRun run, CustomsAssessmentReference reference, List<CustomsRetrievalError> errors, CancellationToken cancellationToken)
    {
        var (mrn, version, type) = (reference.Mrn, reference.Version, reference.DocumentType);
        var archived = await decisions.ListAsync(d => d.Mrn == mrn && d.Version == version && d.DocumentType == type, cancellationToken).ConfigureAwait(false);
        if (archived.Count > 0)
        {
            run.DuplicateCount++;
            return;
        }

        try
        {
            var assessment = await source.FetchAsync(run.Gateway, reference, cancellationToken).ConfigureAwait(false);
            var result = await archive.StoreAsync(assessment, run.Gateway, cancellationToken).ConfigureAwait(false);
            if (result.IsNew)
            {
                run.StoredCount++;
            }
            else
            {
                run.DuplicateCount++;
            }
        }
        catch (Exception failure) when (failure is DomainException or IOException)
        {
            errors.Add(new CustomsRetrievalError(string.Create(CultureInfo.InvariantCulture, $"{mrn}/{version}/{type}"), failure.Message));
        }
    }
}
