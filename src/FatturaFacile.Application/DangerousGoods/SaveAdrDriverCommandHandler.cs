// <copyright file="SaveAdrDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Saves a driver certificate.</summary>
/// <param name="drivers">The drivers dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
/// <param name="clock">The clock dependency.</param>
public sealed class SaveAdrDriverCommandHandler(
    IRepository<AdrDriverCertificate> drivers,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IDateTimeProvider clock)
    : IRequestHandler<SaveAdrDriverCommand, AdrDriverCertificateDto>
{
    /// <inheritdoc/>
    public Task<AdrDriverCertificateDto> Handle(SaveAdrDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdrDriverCertificateDto> HandleCoreAsync(SaveAdrDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = request.Id is { } id
            ? await drivers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_driver_not_found")
            : new AdrDriverCertificate();
        driver.EmployeeId = request.EmployeeId.Or(driver.EmployeeId);
        driver.DriverName = request.DriverName.Or(driver.DriverName) ?? driver.DriverName;
        driver.CfpAdrNumber = request.CfpAdrNumber.Or(driver.CfpAdrNumber) ?? driver.CfpAdrNumber;
        driver.CfpAdrClasses = request.CfpAdrClasses.HasValue ? [.. request.CfpAdrClasses.Value ?? []] : driver.CfpAdrClasses;
        driver.CfpAdrExpiryDate = request.CfpAdrExpiryDate.Or(driver.CfpAdrExpiryDate) ?? driver.CfpAdrExpiryDate;
        if (request.Id is null)
        {
            await drivers.AddAsync(driver, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AdrDriverCertificateDto>(driver) with { IsExpired = driver.CfpAdrExpiryDate < DateOnly.FromDateTime(clock.UtcNow) };
    }
}
