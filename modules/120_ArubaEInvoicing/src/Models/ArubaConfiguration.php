<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaEnvironment;

/**
 * Aruba connection of a tenant: environment, encrypted credentials, cached tokens, tier and hourly usage.
 *
 * @property string $environment
 * @property string|null $username
 * @property string|null $password
 * @property string|null $access_token
 * @property string|null $refresh_token
 * @property CarbonInterface|null $access_token_expires_at
 * @property CarbonInterface|null $refresh_token_expires_at
 * @property string $codice_destinatario
 * @property string|null $webhook_secret
 * @property string|null $webhook_secret_hash
 * @property string|null $sender_vat_code
 * @property string $sender_country_code
 * @property bool $auto_sign
 * @property bool $enabled
 * @property int $tier
 * @property int $hourly_limit
 * @property int $hourly_used
 * @property CarbonInterface|null $hourly_window_started_at
 * @property int $annual_limit
 * @property int|null $used_space_kb
 * @property int|null $max_space_kb
 * @property array<string, mixed>|null $user_info
 * @property CarbonInterface|null $last_signin_at
 * @property CarbonInterface|null $last_connection_test_at
 * @property CarbonInterface|null $last_sync_out_at
 * @property CarbonInterface|null $last_sync_in_at
 * @property CarbonInterface|null $last_multicedenti_sync_at
 * @property CarbonInterface|null $last_usage_update_at
 * @property string|null $last_error
 */
final class ArubaConfiguration extends BaseEnterpriseModel
{
    protected $table = 'aruba_configurations';

    /** @var list<string> */
    protected $hidden = ['username', 'password', 'access_token', 'refresh_token', 'webhook_secret', 'webhook_secret_hash'];

    /** @var list<string> Never written to the audit trail. */
    protected array $auditExclude = ['username', 'password', 'access_token', 'refresh_token', 'webhook_secret', 'webhook_secret_hash', 'user_info'];

    protected function casts(): array
    {
        return [
            'username' => 'encrypted',
            'password' => 'encrypted',
            'access_token' => 'encrypted',
            'refresh_token' => 'encrypted',
            'webhook_secret' => 'encrypted',
            'access_token_expires_at' => 'datetime',
            'refresh_token_expires_at' => 'datetime',
            'hourly_window_started_at' => 'datetime',
            'last_signin_at' => 'datetime',
            'last_connection_test_at' => 'datetime',
            'last_sync_out_at' => 'datetime',
            'last_sync_in_at' => 'datetime',
            'last_multicedenti_sync_at' => 'datetime',
            'last_usage_update_at' => 'datetime',
            'user_info' => 'array',
            'auto_sign' => 'boolean',
            'enabled' => 'boolean',
            'tier' => 'integer',
            'hourly_limit' => 'integer',
            'hourly_used' => 'integer',
            'annual_limit' => 'integer',
        ];
    }

    public function environmentEnum(): ArubaEnvironment
    {
        return ArubaEnvironment::tryFrom($this->environment) ?? ArubaEnvironment::Demo;
    }

    public function hasCredentials(): bool
    {
        return filled($this->username) && filled($this->password);
    }

    public function accessTokenIsValid(int $marginSeconds = 60): bool
    {
        return filled($this->access_token)
            && $this->access_token_expires_at !== null
            && $this->access_token_expires_at->isAfter(now()->addSeconds($marginSeconds));
    }

    public function refreshTokenIsValid(int $marginSeconds = 30): bool
    {
        return filled($this->refresh_token)
            && $this->refresh_token_expires_at !== null
            && $this->refresh_token_expires_at->isAfter(now()->addSeconds($marginSeconds));
    }

    public static function hashSecret(string $secret): string
    {
        return hash('sha256', $secret);
    }
}
