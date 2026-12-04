<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Gateways;

use Illuminate\Http\Client\ConnectionException;
use Modules\ElectronicSignature\Enums\AuthMethod;
use Modules\ElectronicSignature\Enums\Jurisdiction;
use Modules\ElectronicSignature\Enums\ProviderType;
use Modules\ElectronicSignature\Enums\SignatureLevel;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Models\SignatureProviderConfig;

/**
 * Aruba (Aruba PEC / Aruba Sign remote signature, AgID-qualified QTSP): advanced and qualified signatures under eIDAS.
 *
 * OAuth 2.0 client credentials; the signer is identified by SMS code, push to the Aruba Sign app, or SPID / CIE.
 * Credentials (encrypted): `client_id`, `client_secret`, `signer_alias` (the remote signing account of the company).
 */
final class ArubaSignatureProvider extends RemoteHashSigningProvider
{
    public function type(): ProviderType
    {
        return ProviderType::Aruba;
    }

    public function supports(SignatureLevel $level, Jurisdiction $jurisdiction): bool
    {
        return $jurisdiction === Jurisdiction::Eidas && $level !== SignatureLevel::Fes;
    }

    protected function defaultEndpoints(): array
    {
        return ['token' => '/auth/token', 'challenge' => '/remote-sign/challenge', 'sign' => '/remote-sign/sign', 'poll' => '/remote-sign/status'];
    }

    protected function requiredCredentials(): array
    {
        return ['client_id', 'client_secret', 'signer_alias'];
    }

    protected function signerFields(SignatureProviderConfig $config): array
    {
        return ['signer' => $config->credential('signer_alias')];
    }

    protected function fetchToken(SignatureProviderConfig $config): array
    {
        try {
            $response = $this->http($config)->asForm()->post($this->url($config, 'token'), [
                'grant_type' => 'client_credentials',
                'client_id' => $config->credential('client_id'),
                'client_secret' => $config->credential('client_secret'),
            ]);
        } catch (ConnectionException) {
            throw new SignatureException('provider_unavailable', 502);
        }

        $this->ensureSuccessful($response);

        return [(string) $response->json('access_token'), (int) ($response->json('expires_in') ?? 600)];
    }

    protected function channelFor(AuthMethod $method): ?string
    {
        return match ($method) {
            AuthMethod::SmsOtp => 'sms',
            AuthMethod::MobileApp => 'push',
            AuthMethod::SpidCie => 'redirect',
            default => null,
        };
    }
}
