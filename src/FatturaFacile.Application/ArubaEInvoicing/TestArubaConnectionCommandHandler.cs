// <copyright file="TestArubaConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="TestArubaConnectionCommand"/>: owners and administrators only. Aruba not answering is a result of the test, not an error of the
/// request; the tokens Aruba returns are stored protected and never shown.
/// </summary>
/// <param name="access">The access rules.</param>
/// <param name="store">The configuration store.</param>
/// <param name="vault">The vault of the secrets.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a connection test.")]
public sealed class TestArubaConnectionCommandHandler(
    ArubaManagerAccess access,
    ArubaConfigurationStore store,
    ArubaCredentialVault vault,
    IArubaGateway gateway,
    IRepository<ArubaConfiguration> configurations,
    ArubaConfigurationPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<TestArubaConnectionCommand, ArubaConnectionTestDto>
{
    /// <inheritdoc/>
    public Task<ArubaConnectionTestDto> Handle(TestArubaConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ArubaConnectionTestDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(cancellationToken).ConfigureAwait(false);
        var configuration = await store.RequireAsync(cancellationToken).ConfigureAwait(false);
        var result = await SignInAsync(configuration, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        configuration.LastConnectionTestAt = now;
        if (result.Ok)
        {
            configuration.AccessToken = vault.Protect(result.AccessToken);
            configuration.AccessTokenExpiresAt = result.AccessTokenExpiresAt;
            configuration.RefreshToken = vault.Protect(result.RefreshToken);
            configuration.RefreshTokenExpiresAt = result.RefreshTokenExpiresAt;
            configuration.UserInfo = result.UserInfo;
            configuration.UsedSpaceKb = result.UsedSpaceKb ?? configuration.UsedSpaceKb;
            configuration.MaxSpaceKb = result.MaxSpaceKb ?? configuration.MaxSpaceKb;
            configuration.LastSigninAt = now;
            configuration.LastError = null;
        }
        else
        {
            configuration.LastError = result.Error;
        }

        configurations.Update(configuration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var view = await presenter.PresentAsync(configuration, newWebhookSecret: null, cancellationToken).ConfigureAwait(false);
        return new ArubaConnectionTestDto(result.Ok, result.Error, view);
    }

    private async Task<ArubaConnectionResult> SignInAsync(ArubaConfiguration configuration, CancellationToken cancellationToken)
    {
        try
        {
            return await gateway.TestConnectionAsync(vault.AccountOf(configuration), cancellationToken).ConfigureAwait(false);
        }
        catch (UpstreamFailureException failure)
        {
            return ArubaConnectionResult.Refused(failure.Message);
        }
    }
}
