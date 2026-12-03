<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * A connected Microsoft Teams (Entra ID / Graph) tenant, Slack workspace or Google Workspace domain of a company. The OAuth tokens live encrypted
 * and are never serialised.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property PlatformType $platform_type
 * @property string $external_tenant_or_workspace_id
 * @property string|null $external_workspace_name
 * @property array<string, mixed>|null $encrypted_oauth_tokens_json
 * @property string|null $default_alerts_channel_id
 * @property string|null $bot_user_id
 * @property bool $is_active
 * @property string|null $connected_by_user_id
 * @property CarbonInterface|null $last_health_check_at
 * @property string|null $last_health_status
 * @property string|null $last_health_error
 */
final class CollaborationWorkspaceIntegration extends BaseEnterpriseModel
{
    protected $table = 'collaboration_workspace_integrations';

    /** @var list<string> */
    protected $hidden = ['encrypted_oauth_tokens_json'];

    /** @var list<string> */
    protected array $auditExclude = ['encrypted_oauth_tokens_json'];

    protected function casts(): array
    {
        return [
            'platform_type' => PlatformType::class,
            'encrypted_oauth_tokens_json' => 'encrypted:array',
            'is_active' => 'boolean',
            'last_health_check_at' => 'datetime',
        ];
    }

    /**
     * One value of the stored token set (access_token, refresh_token, service_url, ...).
     */
    public function token(string $key): ?string
    {
        $value = ($this->encrypted_oauth_tokens_json ?? [])[$key] ?? null;

        return is_string($value) && $value !== '' ? $value : null;
    }

    /**
     * @param  array<string, mixed>  $values
     */
    public function mergeTokens(array $values): void
    {
        $this->encrypted_oauth_tokens_json = array_merge($this->encrypted_oauth_tokens_json ?? [], $values);
    }
}
