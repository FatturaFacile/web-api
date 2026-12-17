// <copyright file="CreateEdgeGatewayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingEdge.Gateways;

/// <summary>Registers a gateway with a random secret, stored protected.</summary>
/// <param name="gateways">The gateways.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateEdgeGatewayCommandHandler(IRepository<ManufacturingEdgeGateway> gateways, ISecretProtector protector, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateEdgeGatewayCommand, EdgeGatewaySecretDto>
{
    /// <inheritdoc/>
    public Task<EdgeGatewaySecretDto> Handle(CreateEdgeGatewayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EdgeGatewaySecretDto> HandleCoreAsync(CreateEdgeGatewayCommand request, CancellationToken cancellationToken)
    {
        var secret = RandomNumberGenerator.GetHexString(64, lowercase: true);
        var gateway = new ManufacturingEdgeGateway { Name = request.Name!.Trim(), SecretProtected = protector.Protect(secret) };
        await gateways.AddAsync(gateway, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new EdgeGatewaySecretDto(gateway.Id, gateway.Name, secret);
    }
}
