<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use App\Models\Tenant;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Modules\SandboxProvisioning\Models\SandboxOutboundSinkholeLog;

/**
 * Builds the status payload of an environment served to the SPA: progress, badge, TTL, linked tenants, sink-hole counters, the personas of the switcher and
 * the localized texts of the demo screens, all read from the database.
 */
final class SandboxStatusPresenter
{
    public function __construct(private readonly DemoTextRepository $texts) {}

    /**
     * @return array<string, mixed>
     */
    public function present(SandboxEnvironment $environment, string $locale, ?string $activePersona = null, bool $withTexts = true): array
    {
        $locale = DemoTextRepository::normalize($locale);
        $texts = $this->texts->texts($locale);
        $type = $environment->environment_type;
        $badge = $type->badgeCode($environment->mask_pii_on_clone);
        $step = $environment->progress_step;
        $sinkholeTenantIds = $environment->tenantIds();

        $sinkhole = SandboxOutboundSinkholeLog::query()->whereIn('tenant_id', $sinkholeTenantIds);
        $count = (int) (clone $sinkhole)->count();
        $last = $count > 0 ? (clone $sinkhole)->max('occurred_at') : null;

        $payload = [
            'id' => $environment->id,
            'is_sandbox' => true,
            'status' => $environment->status->value,
            'progress_percent' => $environment->progress_percent,
            'progress_step' => $step,
            'progress_label' => $step === null ? null : ($texts['progress.'.$step] ?? null),
            'failure_reason' => $environment->failure_reason === null ? null : (string) $this->texts->text($locale, 'progress.failed', 'failed'),
            'environment_type' => $type->value,
            'badge_code' => $badge,
            'badge_label' => $texts['banner.badge.'.$badge] ?? $badge,
            'banner_message' => $texts[$type->isPublicDemo() ? 'banner.message.demo' : 'banner.message.staging'] ?? null,
            'seed_profile_code' => $environment->seed_profile_code,
            'mask_pii_on_clone' => $environment->mask_pii_on_clone,
            'created_at' => $environment->created_at?->toIso8601String(),
            'expires_at' => $environment->expires_at?->toIso8601String(),
            'seconds_remaining' => $environment->secondsRemaining(),
            'can_reset' => $environment->canReset(),
            'provisioning_duration_ms' => $environment->provisioning_duration_ms,
            'sandbox_tenant_id' => $environment->sandbox_tenant_id,
            'linked_tenants' => $this->linkedTenants($environment),
            'sinkhole' => [
                'active' => true,
                'intercepted_count' => $count,
                'last_intercepted_at' => $last === null ? null : Carbon::parse((string) $last)->toIso8601String(),
            ],
            'active_persona' => $activePersona,
            'personas' => $this->personas($environment, $locale),
            'locale' => $locale,
        ];

        if ($withTexts) {
            $payload['texts'] = $texts;
        }

        return $payload;
    }

    /**
     * @return list<array{tenant_id: string, name: string, country: string|null, role: string}>
     */
    private function linkedTenants(SandboxEnvironment $environment): array
    {
        $links = (array) ($environment->metadata['linked_tenants'] ?? []);
        $ids = $environment->tenantIds();
        $tenants = Tenant::withTrashed()->whereIn('id', $ids)->get(['id', 'name', 'country'])->keyBy('id');
        $result = [];

        foreach ($ids as $id) {
            $tenant = $tenants->get($id);
            $role = 'sandbox';

            foreach ($links as $link) {
                if (($link['tenant_id'] ?? null) === $id) {
                    $role = (string) ($link['role'] ?? 'sandbox');
                }
            }

            $result[] = ['tenant_id' => $id, 'name' => $tenant === null ? '' : (string) $tenant->name, 'country' => $tenant?->country, 'role' => $role];
        }

        return $result;
    }

    /**
     * @return list<array{code: string, role: string, icon: string, label: string, description: string}>
     */
    public function personas(SandboxEnvironment $environment, string $locale): array
    {
        $blueprint = DemoSeedBlueprint::query()->where('code', $environment->seed_profile_code)->first()
            ?? DemoSeedBlueprint::query()->orderBy('sort_order')->first();

        if ($blueprint === null) {
            return [];
        }

        return $this->definitionsOf($blueprint, $locale);
    }

    /**
     * @return list<array{code: string, role: string, icon: string, label: string, description: string}>
     */
    public function definitionsOf(DemoSeedBlueprint $blueprint, string $locale): array
    {
        $result = [];

        foreach ($blueprint->persona_definitions as $definition) {
            $result[] = [
                'code' => (string) $definition['code'],
                'role' => (string) $definition['role'],
                'icon' => (string) ($definition['icon'] ?? 'user'),
                'label' => $blueprint->localized((array) ($definition['labels'] ?? []), $locale),
                'description' => $blueprint->localized((array) ($definition['descriptions'] ?? []), $locale),
            ];
        }

        return $result;
    }

    /**
     * How many sandbox tables the sink-hole counts for a tenant (used by the administration list without building the whole payload).
     */
    public function interceptedCount(string $tenantId): int
    {
        return (int) DB::table('sandbox_outbound_sinkhole_logs')->where('tenant_id', $tenantId)->count();
    }
}
