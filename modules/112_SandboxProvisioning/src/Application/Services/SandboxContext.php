<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use App\Contracts\Sandbox\SandboxGuard;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Modules\SandboxProvisioning\Models\SandboxOutboundSinkholeLog;
use Throwable;

/**
 * Tells whether a tenant is a sandbox, finds its environment and records what the sink-hole intercepts. A sandbox tenant carries `settings.sandbox`
 * ({role: sandbox|template, environment_id}); the flag is read from the tenant already loaded for the request, so the guard costs no query on the hot paths of
 * the outbound integrations. A production tenant never carries it.
 */
final class SandboxContext implements SandboxGuard
{
    public const string ROLE_SANDBOX = 'sandbox';

    public const string ROLE_TEMPLATE = 'template';

    /** @var array<string, SandboxEnvironment|null> */
    private array $environments = [];

    public function __construct(private readonly TenantContext $tenants) {}

    public function isActive(?Tenant $tenant = null): bool
    {
        try {
            $tenant ??= $this->tenants->getTenant();
        } catch (Throwable) {
            return false;
        }

        return $tenant !== null && self::isSandboxTenant($tenant);
    }

    public static function isSandboxTenant(Tenant $tenant): bool
    {
        $settings = $tenant->getAttribute('settings');
        $role = is_array($settings) ? ($settings['sandbox']['role'] ?? null) : null;

        return in_array($role, [self::ROLE_SANDBOX, self::ROLE_TEMPLATE], true);
    }

    /**
     * The environment a sandbox tenant belongs to (a holding demo has one environment for its two tenants).
     */
    public function environmentOf(Tenant $tenant): ?SandboxEnvironment
    {
        $settings = $tenant->getAttribute('settings');
        $environmentId = is_array($settings) ? ($settings['sandbox']['environment_id'] ?? null) : null;

        if (! is_string($environmentId) || $environmentId === '') {
            return null;
        }

        return $this->environments[$environmentId] ??= SandboxEnvironment::query()->find($environmentId);
    }

    public function currentEnvironment(): ?SandboxEnvironment
    {
        $tenant = $this->tenants->getTenant();

        return $tenant === null || ! self::isSandboxTenant($tenant) ? null : $this->environmentOf($tenant);
    }

    public function forget(): void
    {
        $this->environments = [];
    }

    public function capture(string $channel, ?string $destination, ?string $subject, array $payload, ?Tenant $tenant = null): void
    {
        $tenant ??= $this->tenants->getTenant();
        $environment = $tenant === null ? null : $this->environmentOf($tenant);
        $encoded = json_encode($payload, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_PARTIAL_OUTPUT_ON_ERROR);

        SandboxOutboundSinkholeLog::query()->create([
            'tenant_id' => $tenant?->getKey(),
            'sandbox_environment_id' => $environment?->id,
            'channel' => $channel,
            'destination' => $destination === null ? null : mb_substr($destination, 0, 500),
            'subject' => $subject === null ? null : mb_substr($subject, 0, 500),
            'payload' => $payload,
            'payload_hash' => hash('sha256', (string) $encoded),
            'status' => 'intercepted',
            'occurred_at' => now(),
        ]);
    }

    /**
     * Whether a live environment (not purged, not failed) exists for the tenant: used by the persona and reset endpoints before they act.
     */
    public function isLive(?SandboxEnvironment $environment): bool
    {
        return $environment !== null && in_array($environment->status, [EnvironmentStatus::Ready, EnvironmentStatus::Provisioning], true);
    }
}
