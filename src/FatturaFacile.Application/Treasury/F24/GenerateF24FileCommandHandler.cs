// <copyright file="GenerateF24FileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="GenerateF24FileCommand"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="translator">The problem translator.</param>
/// <param name="time">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateF24FileCommandHandler(IRepository<F24Delegation> delegations, F24DelegationStore store, F24IssueTranslator translator, TimeProvider time, IUnitOfWork unitOfWork) : IRequestHandler<GenerateF24FileCommand, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(GenerateF24FileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(GenerateF24FileCommand request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        if (!F24DelegationGuard.IsEditable(delegation))
        {
            return store.Present(delegation, rows);
        }

        var now = time.GetUtcNow().UtcDateTime;
        var issues = F24DelegationRules.Check(delegation, rows, DateOnly.FromDateTime(now));
        if (issues.Count > 0)
        {
            var translated = await translator.TranslateAsync(issues, cancellationToken).ConfigureAwait(false);
            throw new RequestValidationException(translated
                .GroupBy(i => i.Path, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)[.. g.Select(i => i.Message)], StringComparer.Ordinal));
        }

        var content = F24TelematicFileBuilder.Build(delegation, rows, now);
        delegation.Status = F24DelegationStatuses.Generated;
        delegation.FileName = string.Create(CultureInfo.InvariantCulture, $"F24_{delegation.TaxpayerFiscalCode}_{delegation.PaymentDate:yyyyMMdd}.txt");
        delegation.FileContent = content;
        delegation.FileHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
        delegation.GeneratedAt = now;
        delegations.Update(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, rows);
    }
}
