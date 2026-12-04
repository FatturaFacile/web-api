<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Models;

use Enterprise\Foundation\Concerns\HasUuidV7;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentType;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;

/**
 * Aggregate root of a sandbox: a public demo (Swiss, Italian or the dual-country holding) or a masked clone of a production tenant. The record outlives
 * the purge of its tenant, so sandbox_tenant_id is a plain column. tenant_id is the production tenant of a clone (null for the public demos); every query
 * of this model filters explicitly, because a sandbox is looked up from the request of a tenant that is not its own.
 *
 * Metadata: personas (code => {user_id, role}), linked_tenants (the tenants of a holding demo), group_links (intercompany relationships),
 * clone_report (tables copied, rows copied, tables skipped) and ui (blueprint code, company profile).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $source_production_tenant_id
 * @property string $sandbox_tenant_id
 * @property EnvironmentType $environment_type
 * @property string $seed_profile_code
 * @property bool $mask_pii_on_clone
 * @property Carbon|null $expires_at
 * @property EnvironmentStatus $status
 * @property int $progress_percent
 * @property string|null $progress_step
 * @property int $provisioning_duration_ms
 * @property string|null $access_token_hash
 * @property string|null $created_by_user_id
 * @property string $locale
 * @property string|null $failure_reason
 * @property array<string, mixed>|null $metadata
 * @property Carbon|null $purged_at
 */
final class SandboxEnvironment extends Model
{
    use HasUuidV7;

    protected $table = 'sandbox_environments';

    protected $guarded = ['id', 'created_at', 'updated_at'];

    protected $hidden = ['access_token_hash'];

    protected function casts(): array
    {
        return [
            'environment_type' => EnvironmentType::class,
            'status' => EnvironmentStatus::class,
            'mask_pii_on_clone' => 'boolean',
            'expires_at' => 'datetime',
            'purged_at' => 'datetime',
            'metadata' => 'array',
            'progress_percent' => 'integer',
            'provisioning_duration_ms' => 'integer',
        ];
    }

    public function markReady(int $durationMs): void
    {
        $this->forceFill([
            'status' => EnvironmentStatus::Ready,
            'progress_percent' => 100,
            'progress_step' => 'ready',
            'provisioning_duration_ms' => max(0, $durationMs),
            'failure_reason' => null,
        ])->save();
    }

    public function markFailed(string $reason): void
    {
        $this->forceFill([
            'status' => EnvironmentStatus::Failed,
            'failure_reason' => mb_substr($reason, 0, 2000),
        ])->save();
    }

    public function markExpiredPurged(): void
    {
        $this->forceFill([
            'status' => EnvironmentStatus::ExpiredPurged,
            'purged_at' => now(),
            'access_token_hash' => null,
        ])->save();
    }

    public function advance(int $percent, string $step): void
    {
        $this->forceFill(['progress_percent' => min(99, max(0, $percent)), 'progress_step' => $step])->save();
    }

    public function isReady(): bool
    {
        return $this->status === EnvironmentStatus::Ready;
    }

    public function isExpired(?Carbon $at = null): bool
    {
        return $this->expires_at !== null && $this->expires_at->lessThanOrEqualTo($at ?? now());
    }

    /**
     * A sandbox is reset only while it is alive: not while it provisions, not after the purge, not once it expired.
     */
    public function canReset(): bool
    {
        return $this->status === EnvironmentStatus::Ready && ! $this->isExpired();
    }

    /**
     * The guard that keeps every destructive action (reset, purge, persona switch) away from a production tenant.
     *
     * @throws SandboxException
     */
    public function validateNotProduction(?string $tenantId = null): void
    {
        $tenantId ??= $this->sandbox_tenant_id;

        if ($tenantId === '' || $tenantId !== $this->sandbox_tenant_id || ($this->source_production_tenant_id !== null && $tenantId === $this->source_production_tenant_id)) {
            throw SandboxException::productionTenant();
        }
    }

    public function secondsRemaining(): ?int
    {
        return $this->expires_at === null ? null : max(0, (int) now()->diffInSeconds($this->expires_at, false));
    }

    public function hasAccessToken(string $plain): bool
    {
        return $this->access_token_hash !== null && hash_equals($this->access_token_hash, self::hashToken($plain));
    }

    public static function hashToken(string $plain): string
    {
        return hash('sha256', $plain);
    }

    /**
     * @return list<string> ids of the tenants of the environment (the sandbox tenant and, for the holding demo, the linked ones)
     */
    public function tenantIds(): array
    {
        $linked = array_column((array) ($this->metadata['linked_tenants'] ?? []), 'tenant_id');

        return array_values(array_unique(array_filter([$this->sandbox_tenant_id, ...$linked], 'is_string')));
    }
}
