<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentType;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoHoldingLinker;

/**
 * Fills the tenants of an environment: the tenants, the persona users and the data. A seeded demo is a clone of the template tenant of its blueprint (two
 * clones, linked by the holding linker, for the two-country holding); a staging sandbox is a clone of a production tenant followed by the PII masking. The
 * same steps serve the first provisioning (fresh tenants) and the reset (the tenants exist and were emptied).
 */
final class SandboxPopulator
{
    public function __construct(
        private readonly DemoTemplateBuilder $templates,
        private readonly SandboxTenantFactory $tenants,
        private readonly TenantCloner $cloner,
        private readonly PiiMasker $masker,
        private readonly SandboxEnvironmentService $environments,
        private readonly DemoHoldingLinker $linker,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * Fills a seeded demo (Swiss, Italian or holding).
     *
     * @param  bool  $fresh  true when the tenants and the persona users do not exist yet
     */
    public function populateSeeded(SandboxEnvironment $environment, DemoSeedBlueprint $blueprint, bool $fresh): void
    {
        $members = $this->members($environment, $blueprint);

        $environment->advance(8, 'allocating_tenant');
        $templates = [];

        foreach ($members as $index => $member) {
            $templates[$member['tenant_id']] = $this->templates->ensure($member['blueprint']);
            $environment->advance(10 + $index * 5, 'allocating_tenant');
        }

        $tenants = [];

        if ($fresh) {
            foreach ($members as $member) {
                $tenants[] = $this->tenants->createFromProfile($member['tenant_id'], $member['blueprint'], [
                    'role' => SandboxContext::ROLE_SANDBOX,
                    'environment_id' => $environment->id,
                    'blueprint_code' => $member['blueprint']->code,
                ]);
            }

            $environment->advance(25, 'creating_personas');
            $personas = $this->tenants->createPersonas($environment->id, $tenants, $environment->locale, (string) ($blueprint->company_profile['name'] ?? $blueprint->code));
            $this->environments->mergeMetadata($environment, ['personas' => $personas]);
        } else {
            $personas = (array) ($environment->metadata['personas'] ?? []);
            $tenants = array_map(static fn (array $member): Tenant => Tenant::query()->findOrFail($member['tenant_id']), $members);
        }

        $report = [];
        $count = count($members);

        foreach ($members as $index => $member) {
            $template = $templates[$member['tenant_id']];
            $overrides = $this->personaOverrides($template, $personas);
            $base = 30 + (int) (60 * $index / $count);
            $span = (int) (60 / $count);

            $result = $this->cloner->clone(
                (string) $template->template_tenant_id,
                $member['tenant_id'],
                static function (int $done, int $total) use ($environment, $base, $span): void {
                    if ($done % 25 === 0) {
                        $environment->advance($base + (int) ($span * $done / max(1, $total)), 'cloning_snapshot');
                    }
                },
                $overrides,
            );

            $this->carryTenantSettings((string) $template->template_tenant_id, $member['tenant_id']);

            $report[] = ['tenant_id' => $member['tenant_id'], 'blueprint_code' => $member['blueprint']->code, ...$result];
        }

        $groupLinks = [];

        if ($blueprint->isHolding() && count($tenants) === 2) {
            $environment->advance(92, 'linking_holding');
            [$parent, $subsidiary] = $tenants;
            $groupLinks = $this->tenantContext->runWithTenant($parent, fn (): array => $this->linker->link($parent, $subsidiary, $blueprint, CarbonImmutable::today()));
        }

        $environment->advance(97, 'finalizing');
        $this->environments->mergeMetadata($environment, ['clone_report' => $report, 'group_links' => $groupLinks]);
    }

    /**
     * Fills a staging sandbox with a copy of its production tenant.
     */
    public function populateClone(SandboxEnvironment $environment, bool $fresh): void
    {
        $sourceId = (string) $environment->source_production_tenant_id;
        $source = Tenant::query()->find($sourceId);

        if ($source === null || SandboxContext::isSandboxTenant($source)) {
            throw SandboxException::sourceNotCloneable();
        }

        $environment->advance(8, 'allocating_tenant');

        if ($fresh) {
            $tenant = $this->tenants->createFromProduction($environment->sandbox_tenant_id, $source, [
                'role' => SandboxContext::ROLE_SANDBOX,
                'environment_id' => $environment->id,
                'source_tenant_id' => $sourceId,
            ], '(Sandbox)');

            $environment->advance(15, 'creating_personas');
            $personas = $this->tenants->createPersonas($environment->id, [$tenant], $environment->locale, (string) $source->name);
            $this->environments->mergeMetadata($environment, ['personas' => $personas]);

            $admin = $environment->created_by_user_id === null ? null : User::query()->find($environment->created_by_user_id);

            if ($admin !== null) {
                $this->tenants->attach($admin, $tenant, 'owner');
            }
        }

        $result = $this->cloner->clone($sourceId, $environment->sandbox_tenant_id, static function (int $done, int $total) use ($environment): void {
            if ($done % 25 === 0) {
                $environment->advance(20 + (int) (60 * $done / max(1, $total)), 'cloning_snapshot');
            }
        });

        $masking = null;

        if ($environment->mask_pii_on_clone) {
            $environment->advance(85, 'masking_pii');
            $masking = $this->masker->mask($environment->sandbox_tenant_id, $environment->id);
        }

        $environment->advance(97, 'finalizing');
        $this->environments->mergeMetadata($environment, [
            'clone_report' => [['tenant_id' => $environment->sandbox_tenant_id, 'source_tenant_id' => $sourceId, ...$result]],
            'pii_masking' => $masking,
            'cloned_at' => now()->toIso8601String(),
        ]);
    }

    /**
     * @return list<array{tenant_id: string, blueprint: DemoSeedBlueprint}>
     */
    private function members(SandboxEnvironment $environment, DemoSeedBlueprint $blueprint): array
    {
        if (! $blueprint->isHolding()) {
            return [['tenant_id' => $environment->sandbox_tenant_id, 'blueprint' => $blueprint]];
        }

        $members = [];

        foreach ((array) ($environment->metadata['linked_tenants'] ?? []) as $link) {
            $member = DemoSeedBlueprint::query()->where('code', (string) ($link['blueprint_code'] ?? ''))->first();

            if ($member === null || $member->environment_type === EnvironmentType::DualHoldingDemoChIt) {
                throw SandboxException::unknownBlueprint((string) ($link['blueprint_code'] ?? ''));
            }

            $members[] = ['tenant_id' => (string) $link['tenant_id'], 'blueprint' => $member];
        }

        return $members;
    }

    /**
     * The persona users of the template mapped to the persona users of the environment: the copied rows that point to a persona (the employee of the HR persona,
     * the agent of a sale) point to the users of the sandbox.
     *
     * @param  array<string, array<string, mixed>>  $personas
     * @return array<string, string>
     */
    private function personaOverrides(DemoSeedBlueprint $template, array $personas): array
    {
        $overrides = [];

        foreach ((array) ($template->template_report['persona_user_ids'] ?? []) as $code => $templateUserId) {
            if (isset($personas[$code]['user_id'])) {
                $overrides[(string) $templateUserId] = (string) $personas[$code]['user_id'];
            }
        }

        return $overrides;
    }

    /**
     * The seeders keep a few things on the tenant row itself (registered office, QR reference prefix, SDI file counter): the clone gets them from the template,
     * and keeps its own sandbox flag.
     */
    private function carryTenantSettings(string $templateTenantId, string $tenantId): void
    {
        $template = DB::table('tenants')->where('id', $templateTenantId)->first(['settings', 'qrr_prefix', 'sdi_file_counter']);
        $current = DB::table('tenants')->where('id', $tenantId)->value('settings');

        if ($template === null) {
            return;
        }

        $settings = (array) json_decode((string) $template->settings, true);
        $own = (array) json_decode((string) $current, true);
        $settings['sandbox'] = $own['sandbox'] ?? ($settings['sandbox'] ?? []);

        DB::table('tenants')->where('id', $tenantId)->update([
            'settings' => json_encode($settings),
            'qrr_prefix' => $template->qrr_prefix,
            'sdi_file_counter' => $template->sdi_file_counter,
        ]);
    }
}
