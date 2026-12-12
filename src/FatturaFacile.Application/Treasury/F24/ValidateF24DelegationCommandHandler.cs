// <copyright file="ValidateF24DelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="ValidateF24DelegationCommand"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="compliance">The formal checks.</param>
/// <param name="translator">The problem translator.</param>
/// <param name="time">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ValidateF24DelegationCommandHandler(IRepository<F24Delegation> delegations, F24DelegationStore store, F24ComplianceChecker compliance, F24IssueTranslator translator, TimeProvider time, IUnitOfWork unitOfWork) : IRequestHandler<ValidateF24DelegationCommand, F24ValidationDto>
{
    /// <inheritdoc/>
    public Task<F24ValidationDto> Handle(ValidateF24DelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24ValidationDto> HandleCoreAsync(ValidateF24DelegationCommand request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        var now = time.GetUtcNow().UtcDateTime;
        List<F24Issue> issues = [.. F24DelegationRules.Check(delegation, rows, DateOnly.FromDateTime(now))];
        if (string.Equals(request.Format, F24ExportFormats.Entratel, StringComparison.Ordinal))
        {
            issues.AddRange(await compliance.CheckAsync(delegation, rows, cancellationToken).ConfigureAwait(false));
        }

        if (F24DelegationGuard.IsEditable(delegation))
        {
            var clean = issues.Count == 0;
            delegation.Status = clean ? F24DelegationStatuses.Validated : F24DelegationStatuses.Draft;
            delegation.ValidatedAt = clean ? now : null;
            delegations.Update(delegation);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var translated = await translator.TranslateAsync(issues, cancellationToken).ConfigureAwait(false);
        return new F24ValidationDto(issues.Count == 0, translated, store.Present(delegation, rows));
    }
}
