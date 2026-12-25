// <copyright file="CustomsCertificateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Finds, numbers, stores and presents the origin certificates of the company.</summary>
/// <param name="certificates">The certificates.</param>
/// <param name="lines">The goods lines.</param>
/// <param name="queries">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CustomsCertificateStore(
    IRepository<CustomsOriginCertificate> certificates,
    IRepository<CustomsOriginCertificateLine> lines,
    IQueryExecutor queries,
    IDateTimeProvider clock,
    IMapper mapper)
{
    /// <summary>Gets a tracked certificate.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificate.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The certificate does not exist in the company.</exception>
    public async Task<CustomsOriginCertificate> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await certificates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.CertificateNotFound();

    /// <summary>Gets a certificate that can still be cancelled or replaced.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificate.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The certificate is not valid any more.</exception>
    public async Task<CustomsOriginCertificate> RequireIssuedAsync(Guid id, CancellationToken cancellationToken)
    {
        var certificate = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return string.Equals(certificate.Status, CustomsOriginCertificateStatuses.Issued, StringComparison.Ordinal)
            ? certificate
            : throw CustomsErrors.CertificateNotValid(certificate.Status);
    }

    /// <summary>Lists the goods lines of a certificate.</summary>
    /// <param name="certificateId">The certificate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, by position.</returns>
    public async Task<IReadOnlyList<CustomsOriginCertificateLine>> LinesAsync(Guid certificateId, CancellationToken cancellationToken)
    {
        var found = await lines.ListAsync(l => l.CertificateId == certificateId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(l => l.LineNumber)];
    }

    /// <summary>Counts the goods lines of each certificate.</summary>
    /// <param name="ids">The certificates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    public async Task<IReadOnlyDictionary<Guid, int>> LineCountsAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
    {
        var found = await lines.ListAsync(l => ids.Contains(l.CertificateId), cancellationToken).ConfigureAwait(false);
        return found.GroupBy(l => l.CertificateId).ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>Gets the next number of the company for a type and year; call it under the company lock.</summary>
    /// <param name="type">The type.</param>
    /// <param name="year">The year of issue.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextNumberAsync(string type, int year, CancellationToken cancellationToken)
    {
        var prefix = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{CustomsOriginCertificateTypes.NumberPrefix(type)}-{year}-");
        var numbers = await queries.ToListAsync(
            certificates.Query().Where(c => c.CertificateNumber.StartsWith(prefix)).Select(c => c.CertificateNumber),
            cancellationToken).ConfigureAwait(false);
        return CustomsCertificateRules.NextNumber(prefix, numbers);
    }

    /// <summary>Adds a certificate and its goods lines.</summary>
    /// <param name="certificate">The certificate.</param>
    /// <param name="goods">The lines, in order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored lines.</returns>
    public Task<IReadOnlyList<CustomsOriginCertificateLine>> AddAsync(CustomsOriginCertificate certificate, IReadOnlyList<CustomsCertificateLineDto> goods, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        ArgumentNullException.ThrowIfNull(goods);
        return AddCoreAsync(certificate, goods, cancellationToken);
    }

    /// <summary>Presents a certificate.</summary>
    /// <param name="certificate">The certificate.</param>
    /// <param name="goods">Its lines, when one certificate is shown.</param>
    /// <returns>The presentation.</returns>
    public CustomsCertificateDto Present(CustomsOriginCertificate certificate, IReadOnlyList<CustomsOriginCertificateLine>? goods)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        return mapper.Map<CustomsCertificateDto>(certificate) with
        {
            IsExpired = string.Equals(certificate.Status, CustomsOriginCertificateStatuses.Issued, StringComparison.Ordinal) && certificate.ValidUntil < DateOnly.FromDateTime(clock.UtcNow),
            Evaluation = certificate.Evaluation is null ? null : JsonSerializer.Deserialize<CustomsCertificateEvaluationDto>(certificate.Evaluation),
            Lines = goods is null ? null : [.. goods.Select(mapper.Map<CustomsCertificateLineDto>)],
        };
    }

    private async Task<IReadOnlyList<CustomsOriginCertificateLine>> AddCoreAsync(CustomsOriginCertificate certificate, IReadOnlyList<CustomsCertificateLineDto> goods, CancellationToken cancellationToken)
    {
        await certificates.AddAsync(certificate, cancellationToken).ConfigureAwait(false);
        var added = new List<CustomsOriginCertificateLine>(goods.Count);
        foreach (var line in goods)
        {
            var row = new CustomsOriginCertificateLine
            {
                CertificateId = certificate.Id,
                LineNumber = added.Count + 1,
                InvoiceItemId = line.InvoiceItemId,
                Description = line.Description,
                HsCode = line.HsCode!,
                OriginCriterion = line.OriginCriterion,
                OriginCriterionDetail = line.OriginCriterionDetail,
                CountryOfOrigin = line.CountryOfOrigin,
                Quantity = line.Quantity,
                Unit = line.Unit,
                GrossWeightKg = line.GrossWeightKg,
                Value = line.Value,
            };
            await lines.AddAsync(row, cancellationToken).ConfigureAwait(false);
            added.Add(row);
        }

        return added;
    }
}
