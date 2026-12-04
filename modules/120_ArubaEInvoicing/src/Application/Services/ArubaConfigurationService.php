<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use Illuminate\Support\Str;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Infrastructure\ArubaRateLimiter;
use Modules\ArubaEInvoicing\Infrastructure\ArubaTokenManager;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Connection settings of the tenant: environment, credentials, tier, webhook secret, connection test and the usage gauge.
 */
final class ArubaConfigurationService
{
    public const array WebhookEndpoints = ['createInvoice', 'createNotification', 'updateInvoiceStatus', 'updateUsage'];

    public function __construct(
        private readonly ArubaClient $client,
        private readonly ArubaTokenManager $tokens,
        private readonly ArubaRateLimiter $limiter,
    ) {}

    public function current(): ?ArubaConfiguration
    {
        return ArubaConfiguration::query()->first();
    }

    /**
     * @throws ArubaApiException when the tenant has no configuration yet
     */
    public function require(): ArubaConfiguration
    {
        return $this->current() ?? throw ArubaApiException::configuration('not_configured');
    }

    /**
     * @param  array{environment: string, username?: string|null, password?: string|null, codice_destinatario?: string|null, sender_vat_code?: string|null, sender_country_code?: string|null, auto_sign?: bool, enabled?: bool, tier?: int}  $data
     */
    public function save(array $data, ?string $userId = null): ArubaConfiguration
    {
        $configuration = $this->current() ?? new ArubaConfiguration(['created_by' => $userId]);
        $credentialsChanged = $data['environment'] !== $configuration->environment
            || (isset($data['username']) && $data['username'] !== '' && $data['username'] !== $configuration->username)
            || (isset($data['password']) && $data['password'] !== '');

        $configuration->fill([
            'environment' => $data['environment'],
            'codice_destinatario' => strtoupper((string) ($data['codice_destinatario'] ?? $configuration->codice_destinatario ?: config('aruba_einvoicing.recipient_code'))),
            'sender_vat_code' => $data['sender_vat_code'] ?? $configuration->sender_vat_code,
            'sender_country_code' => strtoupper((string) ($data['sender_country_code'] ?? $configuration->sender_country_code ?: 'IT')),
            'auto_sign' => $data['auto_sign'] ?? ($configuration->auto_sign ?? true),
            'enabled' => $data['enabled'] ?? ($configuration->enabled ?? true),
        ]);

        // A blank value keeps the stored secret: the API never sends credentials back, so the form leaves them empty.
        if (! empty($data['username'])) {
            $configuration->username = $data['username'];
        }

        if (! empty($data['password'])) {
            $configuration->password = $data['password'];
        }

        if (isset($data['tier'])) {
            $this->assignTier($configuration, (int) $data['tier']);
        }

        if ($credentialsChanged) {
            $configuration->forceFill([
                'access_token' => null,
                'refresh_token' => null,
                'access_token_expires_at' => null,
                'refresh_token_expires_at' => null,
            ]);
        }

        if (blank($configuration->webhook_secret)) {
            $this->setSecret($configuration, Str::random(48));
        }

        $configuration->save();

        return $configuration;
    }

    /**
     * New API key for the callbacks: the old one stops working at once, so it must be accredited again on the Aruba panel.
     */
    public function rotateWebhookSecret(ArubaConfiguration $configuration): string
    {
        $secret = Str::random(48);
        $this->setSecret($configuration, $secret);
        $configuration->save();

        return $secret;
    }

    /**
     * Sign in (when the token is not valid) and read the account: proves the credentials, the environment and the permissions.
     *
     * @return array{ok: bool, error: string|null, user_info: array<string, mixed>|null}
     */
    public function testConnection(ArubaConfiguration $configuration): array
    {
        try {
            $this->tokens->accessToken($configuration);
            $info = $this->client->userInfo($configuration);

            $configuration->forceFill([
                'user_info' => $info,
                'used_space_kb' => isset($info['usageStatus']['usedSpaceKB']) ? (int) $info['usageStatus']['usedSpaceKB'] : null,
                'max_space_kb' => isset($info['usageStatus']['maxSpaceKB']) ? (int) $info['usageStatus']['maxSpaceKB'] : null,
                'last_connection_test_at' => now(),
                'last_error' => null,
            ])->save();

            return ['ok' => true, 'error' => null, 'user_info' => $info];
        } catch (ArubaApiException $e) {
            $configuration->forceFill(['last_connection_test_at' => now(), 'last_error' => mb_substr($e->getMessage(), 0, 500)])->save();

            return ['ok' => false, 'error' => $e->getMessage(), 'user_info' => null];
        }
    }

    public function assignTier(ArubaConfiguration $configuration, int $tier): void
    {
        $tiers = (array) config('aruba_einvoicing.tiers');
        $tier = array_key_exists($tier, $tiers) ? $tier : 0;

        $configuration->tier = $tier;
        $configuration->hourly_limit = (int) $tiers[$tier]['hourly'];
        $configuration->annual_limit = (int) $tiers[$tier]['annual'];
    }

    /**
     * Callback URLs to accredit on Aruba, one per callback, with the API key to send in the Authorization header.
     *
     * @return array<string, string>
     */
    public function webhookUrls(): array
    {
        $urls = [];

        foreach (self::WebhookEndpoints as $endpoint) {
            $urls[$endpoint] = url('/api/webhooks/aruba/'.$endpoint);
        }

        return $urls;
    }

    /**
     * Account data for the settings page. Credentials, tokens and the webhook secret are never part of it.
     *
     * @return array<string, mixed>
     */
    public function describe(ArubaConfiguration $configuration, bool $revealWebhookSecret = false): array
    {
        $usage = $this->limiter->usage($configuration);

        return [
            'id' => $configuration->id,
            'environment' => $configuration->environment,
            'has_credentials' => $configuration->hasCredentials(),
            'username_hint' => $this->mask((string) $configuration->username),
            'codice_destinatario' => $configuration->codice_destinatario,
            'reference_recipient_code' => config('aruba_einvoicing.recipient_code'),
            'sender_vat_code' => $configuration->sender_vat_code,
            'sender_country_code' => $configuration->sender_country_code,
            'auto_sign' => $configuration->auto_sign,
            'enabled' => $configuration->enabled,
            'tier' => $configuration->tier,
            'tiers' => config('aruba_einvoicing.tiers'),
            'hourly_quota' => $usage,
            'annual_limit' => $configuration->annual_limit,
            'used_space_kb' => $configuration->used_space_kb,
            'max_space_kb' => $configuration->max_space_kb,
            'token_valid' => $configuration->accessTokenIsValid(0),
            'access_token_expires_at' => $configuration->access_token_expires_at?->toIso8601String(),
            'user_info' => $this->publicInfo($configuration),
            'simulator_available' => $configuration->environmentEnum()->hasSimulator(),
            'webhook_urls' => $this->webhookUrls(),
            'webhook_secret' => $revealWebhookSecret ? $configuration->webhook_secret : null,
            'last_signin_at' => $configuration->last_signin_at?->toIso8601String(),
            'last_connection_test_at' => $configuration->last_connection_test_at?->toIso8601String(),
            'last_sync_out_at' => $configuration->last_sync_out_at?->toIso8601String(),
            'last_sync_in_at' => $configuration->last_sync_in_at?->toIso8601String(),
            'last_multicedenti_sync_at' => $configuration->last_multicedenti_sync_at?->toIso8601String(),
            'last_usage_update_at' => $configuration->last_usage_update_at?->toIso8601String(),
            'last_error' => $configuration->last_error,
        ];
    }

    /**
     * @return array<string, mixed>|null
     */
    private function publicInfo(ArubaConfiguration $configuration): ?array
    {
        $info = $configuration->user_info;

        return $info === null ? null : array_intersect_key($info, array_flip(['userDescription', 'countryCode', 'vatCode', 'fiscalCode', 'pec', 'accountStatus', 'usageStatus']));
    }

    private function setSecret(ArubaConfiguration $configuration, string $secret): void
    {
        $configuration->webhook_secret = $secret;
        $configuration->webhook_secret_hash = ArubaConfiguration::hashSecret($secret);
    }

    private function mask(string $value): string
    {
        if ($value === '') {
            return '';
        }

        return mb_substr($value, 0, 2).str_repeat('*', max(0, mb_strlen($value) - 4)).mb_substr($value, -2);
    }
}
