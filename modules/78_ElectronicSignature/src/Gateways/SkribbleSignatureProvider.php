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
 * Skribble (Swiss trust service provider): simple, advanced and qualified signatures under ZertES and eIDAS.
 *
 * The client logs in with the API username and key (`POST /access/login` answers with a JWT); signers are identified by SMS
 * code, Mobile ID / SwissID push, or the video identification Skribble runs. Credentials (encrypted): `username`, `api_key`.
 */
final class SkribbleSignatureProvider extends RemoteHashSigningProvider
{
    public function type(): ProviderType
    {
        return ProviderType::Skribble;
    }

    public function supports(SignatureLevel $level, Jurisdiction $jurisdiction): bool
    {
        return in_array($jurisdiction, [Jurisdiction::Zertes, Jurisdiction::Eidas], true);
    }

    protected function defaultEndpoints(): array
    {
        return ['token' => '/access/login', 'challenge' => '/signature-requests/challenge', 'sign' => '/signature-requests/sign-hash', 'poll' => '/signature-requests/status'];
    }

    protected function requiredCredentials(): array
    {
        return ['username', 'api_key'];
    }

    protected function fetchToken(SignatureProviderConfig $config): array
    {
        try {
            $response = $this->http($config)->post($this->url($config, 'token'), [
                'username' => $config->credential('username'),
                'api-key' => $config->credential('api_key'),
            ]);
        } catch (ConnectionException) {
            throw new SignatureException('provider_unavailable', 502);
        }

        $this->ensureSuccessful($response);

        // Skribble answers with the bare JWT, sometimes quoted.
        return [trim($response->body(), "\" \r\n"), 1800];
    }

    protected function channelFor(AuthMethod $method): ?string
    {
        return match ($method) {
            AuthMethod::SmsOtp => 'sms',
            AuthMethod::MobileApp, AuthMethod::SwissId => 'push',
            AuthMethod::VideoId => 'redirect',
            default => null,
        };
    }
}
