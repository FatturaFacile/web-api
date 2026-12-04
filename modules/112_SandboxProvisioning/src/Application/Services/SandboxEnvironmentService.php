<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use Illuminate\Support\Str;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentType;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

/**
 * Opens the record of an environment before its data exists: the ids of its tenants are allocated now, so the caller can hand the evaluator the id and the
 * access token at once and let him poll the progress while the provisioning job fills the tenants.
 */
final class SandboxEnvironmentService
{
    /**
     * Environment of a public demo (Swiss, Italian or the two-country holding).
     *
     * @return array{0: SandboxEnvironment, 1: string} the environment and the plain access token (shown once)
     */
    public function openDemo(string $blueprintCode, string $locale, ?int $ttlHours = null, ?string $createdByUserId = null): array
    {
        $blueprint = DemoSeedBlueprint::query()->where('code', $blueprintCode)->where('is_active', true)->first();

        if ($blueprint === null) {
            throw SandboxException::unknownBlueprint($blueprintCode);
        }

        $token = Str::random(48);
        $parentId = (string) Str::uuid7();
        $metadata = ['blueprint_code' => $blueprint->code];

        if ($blueprint->isHolding()) {
            $members = (array) $blueprint->holding_members;
            $subsidiaryId = (string) Str::uuid7();
            $metadata['linked_tenants'] = [
                ['tenant_id' => $parentId, 'role' => 'parent', 'blueprint_code' => (string) ($members['parent'] ?? '')],
                ['tenant_id' => $subsidiaryId, 'role' => 'subsidiary', 'blueprint_code' => (string) ($members['subsidiary'] ?? '')],
            ];
        }

        $environment = SandboxEnvironment::query()->create([
            'tenant_id' => null,
            'source_production_tenant_id' => null,
            'sandbox_tenant_id' => $parentId,
            'environment_type' => $blueprint->environment_type,
            'seed_profile_code' => $blueprint->code,
            'mask_pii_on_clone' => false,
            'expires_at' => now()->addHours($this->ttl($ttlHours)),
            'status' => EnvironmentStatus::Provisioning,
            'progress_percent' => 0,
            'progress_step' => 'queued',
            'access_token_hash' => SandboxEnvironment::hashToken($token),
            'created_by_user_id' => $createdByUserId,
            'locale' => DemoTextRepository::normalize($locale),
            'metadata' => $metadata,
        ]);

        return [$environment, $token];
    }

    /**
     * Environment of a masked clone of a production tenant.
     */
    public function openClone(string $sourceTenantId, string $createdByUserId, bool $maskPii, ?int $ttlHours, string $locale): SandboxEnvironment
    {
        return SandboxEnvironment::query()->create([
            'tenant_id' => $sourceTenantId,
            'source_production_tenant_id' => $sourceTenantId,
            'sandbox_tenant_id' => (string) Str::uuid7(),
            'environment_type' => EnvironmentType::ClonedProductionSandbox,
            'seed_profile_code' => 'cloned-production',
            'mask_pii_on_clone' => $maskPii,
            'expires_at' => now()->addHours($this->ttl($ttlHours)),
            'status' => EnvironmentStatus::Provisioning,
            'progress_percent' => 0,
            'progress_step' => 'queued',
            'created_by_user_id' => $createdByUserId,
            'locale' => DemoTextRepository::normalize($locale),
            'metadata' => ['source_tenant_id' => $sourceTenantId],
        ]);
    }

    public function ttl(?int $hours): int
    {
        $default = max(1, (int) config('sandbox_demo.ttl_hours', 24));
        $max = max($default, (int) config('sandbox_demo.max_ttl_hours', 24 * 14));

        return $hours === null ? $default : max(1, min($max, $hours));
    }

    /**
     * Adds keys to the metadata of an environment without losing the ones that are there.
     *
     * @param  array<string, mixed>  $values
     */
    public function mergeMetadata(SandboxEnvironment $environment, array $values): void
    {
        $environment->forceFill(['metadata' => [...(array) $environment->metadata, ...$values]])->save();
    }
}
