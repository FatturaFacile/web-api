// <copyright file="SaveCustomsMasterRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="SaveCustomsMasterRecordCommand"/>: a company has one row per code, and generic rows are read-only.</summary>
/// <param name="records">The code tables.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCustomsMasterRecordCommandHandler(IRepository<CustomsMasterRecord> records, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveCustomsMasterRecordCommand, CustomsMasterRecordDto>
{
    private const string TenantSource = "tenant";

    /// <inheritdoc/>
    public Task<CustomsMasterRecordDto> Handle(SaveCustomsMasterRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CustomsMasterRecord row, SaveCustomsMasterRecordCommand request)
    {
        row.Code = request.Code.Or(row.Code) ?? row.Code;
        row.TariffCode = request.TariffCode.Or(row.TariffCode);
        row.NameDe = request.NameDe.Or(row.NameDe);
        row.NameFr = request.NameFr.Or(row.NameFr);
        row.NameIt = request.NameIt.Or(row.NameIt);
        row.NameEn = request.NameEn.Or(row.NameEn);
        row.ValidFrom = request.ValidFrom.Or(row.ValidFrom);
        row.ValidTo = request.ValidTo.Or(row.ValidTo);
        row.IsActive = request.IsActive.Or(row.IsActive) ?? row.IsActive;
    }

    private async Task<CustomsMasterRecordDto> HandleCoreAsync(SaveCustomsMasterRecordCommand request, CancellationToken cancellationToken)
    {
        if (!CustomsMasterDataTypes.All.Contains(request.DataType, StringComparer.Ordinal))
        {
            throw CustomsErrors.MasterTypeNotFound();
        }

        CustomsMasterRecord row;
        if (request.Id is { } id)
        {
            row = await records.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
                && string.Equals(found.DataType, request.DataType, StringComparison.Ordinal)
                    ? found
                    : throw CustomsErrors.MasterRecordNotFound();
            if (row.TenantId is null)
            {
                throw CustomsErrors.GenericRecordReadOnly();
            }

            Apply(row, request);
        }
        else
        {
            row = new CustomsMasterRecord { DataType = request.DataType, Source = TenantSource };
            Apply(row, request);
        }

        var (rowId, type, code, tariff) = (row.Id, row.DataType, row.Code, row.TariffCode);
        var namesakes = await records.ListAsync(r => r.DataType == type && r.Code == code && r.TariffCode == tariff, cancellationToken).ConfigureAwait(false);
        if (namesakes.Any(r => r.Id != rowId && r.TenantId is not null))
        {
            throw RequestValidationException.ForField("code", "The code has already been taken.");
        }

        if (request.Id is null)
        {
            await records.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomsMasterRecordDto>(row);
    }
}
