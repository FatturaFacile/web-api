<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;

/**
 * @mixin CertifiedMailAccount
 */
final class AccountResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'name' => $this->name,
            'provider_type' => $this->provider_type->value,
            'preset' => $this->preset,
            'jurisdiction' => $this->jurisdiction,
            'address' => $this->address,
            'imap_host' => $this->imap_host,
            'imap_port' => $this->imap_port,
            'imap_encryption' => $this->imap_encryption,
            'smtp_host' => $this->smtp_host,
            'smtp_port' => $this->smtp_port,
            'smtp_encryption' => $this->smtp_encryption,
            'username' => $this->username,
            'has_password' => $this->getRawOriginal('password') !== null,
            'api_base_url' => $this->api_base_url,
            'has_api_key' => $this->getRawOriginal('api_key') !== null,
            'organization_certificate_subject' => $this->organization_certificate_subject,
            'compliance_flags' => $this->compliance_flags ?? ['zertes' => false, 'oel_lp' => false, 'schkg' => false, 'lp' => false],
            'polling_interval_minutes' => $this->polling_interval_minutes,
            'default_assignee_user_id' => $this->default_assignee_user_id,
            'default_assignee_role' => $this->default_assignee_role,
            'auto_archive' => $this->auto_archive,
            'is_active' => $this->is_active,
            'connection_status' => $this->connection_status->value,
            'last_sync_at' => $this->last_sync_at?->toIso8601String(),
            'last_error' => $this->last_error,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
