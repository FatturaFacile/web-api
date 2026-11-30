<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ConnectionStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;

/**
 * A certified mailbox: an Italian PEC / European REM account (IMAP/S + SMTP/S) or a Swiss IncaMail / PrivaSphere account (API or mail gateway).
 *
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string $name
 * @property ProviderType $provider_type
 * @property string $preset
 * @property string $jurisdiction
 * @property string $address
 * @property string|null $imap_host
 * @property int|null $imap_port
 * @property string $imap_encryption
 * @property string|null $smtp_host
 * @property int|null $smtp_port
 * @property string $smtp_encryption
 * @property string|null $username
 * @property string|null $password
 * @property string|null $api_base_url
 * @property string|null $api_key
 * @property string|null $organization_certificate
 * @property string|null $organization_certificate_subject
 * @property array<string, bool>|null $compliance_flags
 * @property int $polling_interval_minutes
 * @property string|null $default_assignee_user_id
 * @property string|null $default_assignee_role
 * @property bool $auto_archive
 * @property bool $is_active
 * @property int|null $uid_validity
 * @property int $last_uid
 * @property string|null $api_watermark
 * @property ConnectionStatus $connection_status
 * @property CarbonInterface|null $last_sync_at
 * @property string|null $last_error
 */
final class CertifiedMailAccount extends BaseEnterpriseModel
{
    protected $table = 'certified_mail_accounts';

    /** @var list<string> */
    protected $hidden = ['password', 'api_key', 'organization_certificate'];

    protected function casts(): array
    {
        return [
            'provider_type' => ProviderType::class,
            'connection_status' => ConnectionStatus::class,
            'password' => 'encrypted',
            'api_key' => 'encrypted',
            'organization_certificate' => 'encrypted',
            'compliance_flags' => 'array',
            'auto_archive' => 'boolean',
            'is_active' => 'boolean',
            'imap_port' => 'integer',
            'smtp_port' => 'integer',
            'polling_interval_minutes' => 'integer',
            'last_uid' => 'integer',
            'uid_validity' => 'integer',
            'last_sync_at' => 'datetime',
        ];
    }

    /** @return HasMany<CertifiedMessage, $this> */
    public function messages(): HasMany
    {
        return $this->hasMany(CertifiedMessage::class, 'certified_mail_account_id');
    }

    /**
     * Whether the account is due for a new poll according to its polling interval.
     */
    public function isDue(CarbonInterface $now): bool
    {
        return $this->is_active && ($this->last_sync_at === null || $this->last_sync_at->copy()->addMinutes($this->polling_interval_minutes)->lte($now));
    }
}
