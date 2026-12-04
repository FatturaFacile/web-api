<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\DomainSeederCatalog;

/**
 * Builds and keeps the template snapshot of a blueprint: a hidden tenant, with no member but its own persona users, filled once by the deterministic domain
 * seeders with twelve months of coherent history. Every provisioning then clones the template (id remapping and bulk inserts), which is what keeps a demo under
 * fifteen seconds. The template is rebuilt with `sandbox:build-snapshots` (the scheduler refreshes it weekly, so the history ends at most a week ago).
 */
final class DemoTemplateBuilder
{
    public function __construct(
        private readonly SandboxTenantFactory $tenants,
        private readonly TenantContext $tenantContext,
        private readonly SandboxDataPurger $purger,
    ) {}

    /**
     * The blueprint with a usable template, built when it does not exist yet (the slow path of the very first launch).
     */
    public function ensure(DemoSeedBlueprint $blueprint): DemoSeedBlueprint
    {
        if ($blueprint->isHolding()) {
            throw SandboxException::snapshotMissing($blueprint->code);
        }

        if ($blueprint->hasTemplate() && Tenant::query()->whereKey($blueprint->template_tenant_id)->exists()) {
            return $blueprint;
        }

        return $this->build($blueprint);
    }

    /**
     * Whether the template is older than the given number of days (or missing).
     */
    public function isStale(DemoSeedBlueprint $blueprint, int $days): bool
    {
        return ! $blueprint->hasTemplate() || $blueprint->template_built_at === null || $blueprint->template_built_at->lessThan(now()->subDays($days));
    }

    /**
     * Builds a fresh template and replaces the previous one.
     */
    public function build(DemoSeedBlueprint $blueprint): DemoSeedBlueprint
    {
        $startedAt = hrtime(true);
        $previous = $blueprint->template_tenant_id;
        $previousPersonas = array_values((array) ($blueprint->template_report['persona_user_ids'] ?? []));
        $tenantId = (string) Str::uuid7();
        $anchor = CarbonImmutable::today();
        $report = ['domains' => [], 'rows' => 0, 'persona_user_ids' => []];

        DB::transaction(function () use ($blueprint, $tenantId, $anchor, &$report): void {
            $tenant = $this->tenants->createFromProfile($tenantId, $blueprint, [
                'role' => SandboxContext::ROLE_TEMPLATE,
                'blueprint_code' => $blueprint->code,
            ]);

            $personas = $this->tenants->createPersonas($tenantId, [$tenant], $blueprint->default_locale, (string) ($blueprint->company_profile['name'] ?? $blueprint->code));
            $personaIds = array_map(static fn (array $persona): string => $persona['user_id'], $personas);
            $report['persona_user_ids'] = $personaIds;

            $context = new DemoSeedContext($tenant, $blueprint, $anchor, $personaIds);

            $this->tenantContext->runWithTenant($tenant, function () use ($context, &$report): void {
                foreach (DomainSeederCatalog::classes() as $class) {
                    /** @var DemoDomainSeeder $seeder */
                    $seeder = app($class);

                    if (! $seeder->supports($context)) {
                        continue;
                    }

                    $rows = $seeder->seed($context);
                    $report['domains'][$seeder->code()] = $rows;
                    $report['rows'] += $rows;
                }
            });
        });

        $blueprint->forceFill([
            'template_tenant_id' => $tenantId,
            'template_built_at' => now(),
            'template_build_ms' => (int) ((hrtime(true) - $startedAt) / 1_000_000),
            'template_report' => $report,
        ])->save();

        if ($previous !== null && $previous !== $tenantId) {
            $this->discard($previous, $previousPersonas);
        }

        return $blueprint->refresh();
    }

    /**
     * Removes a template tenant that was replaced, with its persona users.
     *
     * @param  list<string>  $personaUserIds
     */
    public function discard(string $templateTenantId, array $personaUserIds = []): void
    {
        $this->purger->purge($templateTenantId);
        $tenant = Tenant::withTrashed()->find($templateTenantId);

        if ($tenant !== null) {
            DB::table('tenant_user')->where('tenant_id', $templateTenantId)->delete();
            $tenant->forceDelete();
        }

        if ($personaUserIds !== []) {
            DB::table('users')->whereIn('id', $personaUserIds)->where('email', 'like', '%@'.config('sandbox_demo.persona_email_domain'))->delete();
        }
    }
}
