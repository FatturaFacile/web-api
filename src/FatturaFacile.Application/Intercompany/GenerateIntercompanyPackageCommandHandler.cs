// <copyright file="GenerateIntercompanyPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GenerateIntercompanyPackageCommand"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="packages">The packages.</param>
/// <param name="builder">The package builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed class GenerateIntercompanyPackageCommandHandler(
    IntercompanyRunAccess access,
    IRepository<IntercompanyConsolidationPackage> packages,
    IntercompanyPackages builder,
    IUnitOfWork unitOfWork,
    ILogger<GenerateIntercompanyPackageCommandHandler> logger)
    : IRequestHandler<GenerateIntercompanyPackageCommand, IntercompanyPackageDto>
{
    /// <inheritdoc />
    public Task<IntercompanyPackageDto> Handle(GenerateIntercompanyPackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyPackageDto> HandleCoreAsync(GenerateIntercompanyPackageCommand request, CancellationToken cancellationToken)
    {
        var (run, group) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        var package = await builder.BuildAsync(run, group, request.Standard!, cancellationToken).ConfigureAwait(false);
        await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        IntercompanyLog.PackageGenerated(logger, package.Id, run.Id, package.Standard);
        return builder.Present(package, withPayload: false);
    }
}
