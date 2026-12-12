// <copyright file="ExportF24EntratelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Runs the telematic checks and stores the fixed length Entratel flow.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="compliance">The telematic checks.</param>
/// <param name="translator">The issue translator.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="time">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportF24EntratelCommandHandler(IRepository<F24Delegation> delegations, F24DelegationStore store, F24ComplianceChecker compliance, F24IssueTranslator translator, IRepository<BankAccount> bankAccounts, IRepository<Tenant> tenants, ITenantProvider tenantProvider, TimeProvider time, IUnitOfWork unitOfWork) : IRequestHandler<ExportF24EntratelCommand, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(ExportF24EntratelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(ExportF24EntratelCommand request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        F24DelegationGuard.EnsureEditable(delegation);
        var now = time.GetUtcNow().UtcDateTime;
        List<F24Issue> issues = [.. F24DelegationRules.Check(delegation, rows, DateOnly.FromDateTime(now))];
        issues.AddRange(await compliance.CheckAsync(delegation, rows, cancellationToken).ConfigureAwait(false));
        if (issues.Count > 0)
        {
            var translated = await translator.TranslateAsync(issues, cancellationToken).ConfigureAwait(false);
            throw new RequestValidationException(translated
                .GroupBy(i => i.Path, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)[.. g.Select(i => i.Message)], StringComparer.Ordinal));
        }

        var account = delegation.BankAccountId is { } bankId ? await bankAccounts.GetByIdAsync(bankId, cancellationToken).ConfigureAwait(false) : null;
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var content = F24EntratelFileBuilder.Build(delegation, rows, account?.Iban, new F24EntratelSupplier(tenant?.FiscalCode, now));
        delegation.Status = F24DelegationStatuses.Generated;
        delegation.ExportFormat = F24ExportFormats.Entratel;
        delegation.EntratelFileName = string.Create(CultureInfo.InvariantCulture, $"IT{delegation.TaxpayerFiscalCode}_F24_{delegation.PaymentDate:yyyyMMdd}.f24");
        delegation.EntratelContent = content;
        delegation.EntratelHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
        delegation.ValidatedAt ??= now;
        delegation.GeneratedAt = now;
        delegation.ExportedAt = now;
        delegations.Update(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, rows);
    }
}
