<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Gateways;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Cache;
use Modules\ElectronicSignature\DTOs\ChallengeResult;
use Modules\ElectronicSignature\DTOs\ConnectionTestResult;
use Modules\ElectronicSignature\DTOs\PreparedPdf;
use Modules\ElectronicSignature\DTOs\SigningInput;
use Modules\ElectronicSignature\DTOs\WebhookEvent;
use Modules\ElectronicSignature\Enums\AuthMethod;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Models\SignatureEnvelope;
use Modules\ElectronicSignature\Models\SignatureProviderConfig;
use Modules\ElectronicSignature\Models\SignatureRecipient;

/**
 * The shared flow of the remote-signature trust service providers that authenticate with a bearer token, start an identity
 * challenge per signer (SMS code, push, redirect to an eID / video identification) and sign the SHA-256 digest of the PDF
 * ByteRange, returning a CMS with the time stamp (RFC 3161) and the revocation data embedded for PAdES-LTV.
 *
 * A subclass names its credentials, its default endpoint paths (assigned at onboarding, overridable per company in
 * `settings.endpoints.token|challenge|sign|poll`), the way it obtains the bearer token and the identity channels it offers.
 * Callbacks are not used: the platform polls the transaction, so `parseWebhook` always refuses.
 */
abstract class RemoteHashSigningProvider extends HashSigningProvider
{
    /**
     * @return array<string, string> endpoint name => default path (`token`, `challenge`, `sign`, `poll`)
     */
    abstract protected function defaultEndpoints(): array;

    /**
     * @return list<string> credential keys that must be present for a live connection
     */
    abstract protected function requiredCredentials(): array;

    /**
     * Obtains a bearer token.
     *
     * @return array{0: string, 1: int} the token and its lifetime in seconds
     *
     * @throws SignatureException
     */
    abstract protected function fetchToken(SignatureProviderConfig $config): array;

    /**
     * The identity channel the provider uses for an authentication method, null when it does not offer it.
     * One of `sms`, `push`, `redirect`.
     */
    abstract protected function channelFor(AuthMethod $method): ?string;

    /**
     * Extra fields the provider expects in the signing request (the remote signing account, the signature profile).
     *
     * @return array<string, mixed>
     */
    protected function signerFields(SignatureProviderConfig $config): array
    {
        return [];
    }

    final public function testConnection(SignatureProviderConfig $config): ConnectionTestResult
    {
        if ($config->is_sandbox) {
            return new ConnectionTestResult(true, 'sandbox_ok');
        }

        foreach ($this->requiredCredentials() as $key) {
            if ($config->credential($key) === null) {
                return new ConnectionTestResult(false, 'credentials_missing');
            }
        }

        try {
            $this->accessToken($config, fresh: true);
        } catch (SignatureException $exception) {
            return new ConnectionTestResult(false, $exception->errorCode() === 'provider_rejected' ? 'credentials_rejected' : 'unreachable');
        }

        return new ConnectionTestResult(true, 'authenticated');
    }

    final public function startChallenge(SignatureEnvelope $envelope, SignatureRecipient $recipient, SignatureProviderConfig $config): ChallengeResult
    {
        $channel = $this->channelFor($recipient->auth_method) ?? throw new SignatureException('auth_method_not_supported');

        if ($channel !== 'redirect' && ($recipient->phone === null || $recipient->phone === '')) {
            throw new SignatureException('phone_required');
        }

        if ($config->is_sandbox) {
            $code = $channel === 'sms' && ! app()->isProduction() ? '000000' : null;

            return new ChallengeResult($channel === 'sms' ? ChallengeResult::Otp : ChallengeResult::Push, channel: $channel, sandboxCode: $code);
        }

        try {
            $response = $this->http($config)->withToken($this->accessToken($config))->post($this->url($config, 'challenge'), [
                ...$this->signerFields($config),
                'channel' => $channel,
                'method' => $recipient->auth_method->value,
                'msisdn' => $recipient->phone,
                'email' => $recipient->email,
                'name' => $recipient->full_name,
                'language' => strtolower(substr($envelope->locale, 0, 2)),
                'reference' => $envelope->verification_code,
            ]);
        } catch (ConnectionException) {
            throw new SignatureException('provider_unavailable', 502);
        }

        $this->ensureSuccessful($response);
        $recipient->forceFill(['external_id' => (string) ($response->json('transactionId') ?? $response->json('id'))])->save();

        $url = $response->json('redirectUrl');
        $hasUrl = is_string($url) && $url !== '';

        return new ChallengeResult(
            $hasUrl ? ChallengeResult::Redirect : ($channel === 'sms' ? ChallengeResult::Otp : ChallengeResult::Push),
            reference: $recipient->external_id,
            url: $hasUrl ? $url : null,
            channel: $channel,
        );
    }

    final protected function requestSignature(SignatureEnvelope $envelope, SignatureRecipient $recipient, SignatureProviderConfig $config, PreparedPdf $prepared, SigningInput $input): array
    {
        try {
            $response = $this->http($config)->withToken($this->accessToken($config))->post($this->url($config, 'sign'), [
                ...$this->signerFields($config),
                'transactionId' => $recipient->external_id,
                'otp' => $input->otp,
                'level' => $this->levelCode($envelope),
                'format' => 'PADES',
                'hashes' => [['algorithm' => 'SHA-256', 'value' => $prepared->digestBase64()]],
                'timestamp' => true,
                'ltv' => true,
            ]);
        } catch (ConnectionException) {
            throw new SignatureException('provider_unavailable', 502);
        }

        if ($response->status() === 422 || $response->status() === 401) {
            return ['status' => 'failed', 'evidence' => ['detail' => mb_substr((string) ($response->json('message') ?? $response->json('error') ?? ''), 0, 200)]];
        }

        $this->ensureSuccessful($response);

        return $this->normalise($response->json() ?? []);
    }

    final protected function pollSignature(SignatureEnvelope $envelope, SignatureRecipient $recipient, SignatureProviderConfig $config, PreparedPdf $prepared): array
    {
        try {
            $response = $this->http($config)->withToken($this->accessToken($config))->get($this->url($config, 'poll').'/'.rawurlencode((string) $recipient->external_id));
        } catch (ConnectionException) {
            throw new SignatureException('provider_unavailable', 502);
        }

        $this->ensureSuccessful($response);

        return $this->normalise($response->json() ?? []);
    }

    protected function assertSandboxChallenge(SignatureRecipient $recipient, SigningInput $input): void
    {
        if ($recipient->auth_method === AuthMethod::SmsOtp && $input->otp !== '000000') {
            throw new SignatureException('otp_invalid');
        }
    }

    final public function envelopeIdFromWebhook(string $payload): ?string
    {
        return null;
    }

    final public function parseWebhook(string $payload, array $headers, SignatureProviderConfig $config): WebhookEvent
    {
        throw new SignatureException('webhook_not_supported', 404);
    }

    /**
     * Qualified signatures (ZertES art. 14 para. 2bis CO, eIDAS art. 3 no. 12) are requested as `QES`, advanced ones as `AES`.
     */
    protected function levelCode(SignatureEnvelope $envelope): string
    {
        return match ($envelope->required_level->value) {
            'FEQ' => 'QES',
            'FEA' => 'AES',
            default => 'SES',
        };
    }

    /**
     * @param  array<string, mixed>  $json
     * @return array{status: string, cms?: string|null, serial?: string|null, subject?: string|null, external_id?: string|null, receipt?: string|null, evidence?: array<string, mixed>}
     */
    protected function normalise(array $json): array
    {
        $status = strtolower((string) ($json['status'] ?? ''));
        $transaction = (string) ($json['transactionId'] ?? $json['id'] ?? '');

        if (in_array($status, ['pending', 'waiting', 'in_progress', 'open'], true)) {
            return ['status' => 'pending', 'external_id' => $transaction];
        }

        $signature = $json['signatures'][0]['cms'] ?? $json['signature'] ?? $json['signedDocument'] ?? null;

        if (! in_array($status, ['signed', 'completed', 'ok', 'success'], true) || ! is_string($signature) || $signature === '') {
            return ['status' => 'failed', 'evidence' => ['detail' => (string) ($json['message'] ?? $status)]];
        }

        return [
            'status' => 'signed',
            'cms' => (string) base64_decode($signature, true),
            'serial' => isset($json['certificate']['serial']) ? (string) $json['certificate']['serial'] : null,
            'subject' => isset($json['certificate']['subject']) ? (string) $json['certificate']['subject'] : null,
            'external_id' => $transaction,
            'receipt' => $transaction,
            'evidence' => ['timestamp' => (bool) ($json['timestamp'] ?? true), 'ltv' => (bool) ($json['ltv'] ?? true)],
        ];
    }

    final protected function accessToken(SignatureProviderConfig $config, bool $fresh = false): string
    {
        $key = 'esig:'.$this->type()->value.':token:'.$config->id;

        if (! $fresh && is_string($cached = Cache::get($key))) {
            return $cached;
        }

        [$token, $lifetime] = $this->fetchToken($config);

        if ($token === '') {
            throw new SignatureException('provider_rejected', 422);
        }

        Cache::put($key, $token, max(60, $lifetime - 60));

        return $token;
    }

    final protected function url(SignatureProviderConfig $config, string $endpoint): string
    {
        $path = (string) (($config->setting('endpoints') ?? [])[$endpoint] ?? $this->defaultEndpoints()[$endpoint]);

        return $this->baseUrl($config).'/'.ltrim($path, '/');
    }
}
