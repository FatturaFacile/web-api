// <copyright file="RegistryLookupHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The Zefix and VIES verifications (Laravel "RegistryLookupService").</summary>
/// <param name="gateway">The registries.</param>
/// <param name="vault">The vault (profile).</param>
/// <param name="profiles">The profiles.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegistryLookupHandlers(
    ICompanyRegistryGateway gateway,
    SupplierVault vault,
    IRepository<SupplierMasterProfile> profiles,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LookupZefixCommand, ZefixLookupResult>,
      IRequestHandler<LookupViesCommand, ViesLookupResult>
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <inheritdoc/>
    public Task<ZefixLookupResult> Handle(LookupZefixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return LookupZefixCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ViesLookupResult> Handle(LookupViesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return LookupViesCoreAsync(request, cancellationToken);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) || string.Equals(value, "---", StringComparison.Ordinal) ? null : value.Trim();

    private async Task RecordAsync<T>(Guid? supplierId, T result, Action<SupplierMasterProfile> apply, CancellationToken cancellationToken)
    {
        if (supplierId is not { } id)
        {
            return;
        }

        var found = await vault.ProfileAsync(id, cancellationToken).ConfigureAwait(false);
        var profile = found is null ? null : await profiles.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
        if (profile is null)
        {
            return;
        }

        apply(profile);
        profile.LookupPayload = JsonSerializer.Serialize(result, Json);
        profiles.Update(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<ZefixLookupResult> LookupZefixCoreAsync(LookupZefixCommand request, CancellationToken cancellationToken)
    {
        var uid = SupplierIdentifiers.SwissUid(request.Uid);
        if (!string.IsNullOrEmpty(request.Uid) && uid is null)
        {
            return new ZefixLookupResult("invalid_uid", FormalValid: false, Company: null, Candidates: []);
        }

        var found = await gateway.SearchZefixAsync(uid?.Digits, uid is null ? request.Name : null, cancellationToken).ConfigureAwait(false);
        if (found is null)
        {
            return new ZefixLookupResult("unavailable", uid is not null, Company: null, Candidates: []);
        }

        if (found.Count == 0)
        {
            return new ZefixLookupResult("not_found", uid is not null, Company: null, Candidates: []);
        }

        var result = new ZefixLookupResult("ok", uid is not null, found[0], found);
        await RecordAsync(
            request.SupplierId,
            result,
            profile =>
            {
                profile.ZefixVerifiedAt = clock.UtcNow;
                profile.LegalSeat ??= found[0].LegalSeat;
                profile.LegalForm ??= found[0].LegalForm;
            },
            cancellationToken).ConfigureAwait(false);
        return result;
    }

    private async Task<ViesLookupResult> LookupViesCoreAsync(LookupViesCommand request, CancellationToken cancellationToken)
    {
        var country = request.CountryCode!.ToUpperInvariant();
        var number = request.VatNumber!.Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        number = number.StartsWith(country, StringComparison.Ordinal) ? number[country.Length..] : number;
        if (string.Equals(country, "IT", StringComparison.Ordinal) && SupplierIdentifiers.PartitaIva(number) is null)
        {
            return new ViesLookupResult("invalid_format", FormalValid: false, Valid: false, Name: null, Address: null, country, number, clock.UtcNow);
        }

        var answer = await gateway.CheckVatAsync(country, number, cancellationToken).ConfigureAwait(false);
        if (answer is null)
        {
            return new ViesLookupResult("unavailable", FormalValid: true, Valid: false, Name: null, Address: null, country, number, clock.UtcNow);
        }

        var result = new ViesLookupResult(
            answer.Valid ? "ok" : "invalid",
            FormalValid: true,
            answer.Valid,
            Clean(answer.Name),
            Clean(answer.Address),
            country,
            number,
            clock.UtcNow);
        if (answer.Valid)
        {
            await RecordAsync(request.SupplierId, result, profile => profile.ViesVerifiedAt = clock.UtcNow, cancellationToken).ConfigureAwait(false);
        }

        return result;
    }
}
