<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Database\Seeders\SandboxProvisioning\DemoBlueprintCatalog;
use Database\Seeders\SandboxProvisioningReferenceSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\SandboxProvisioning\Application\Services\SandboxContext;
use Modules\SandboxProvisioning\Application\Services\SandboxTenantFactory;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoHoldingLinker;
use Modules\SandboxProvisioning\Seeding\Holding\HoldingGroupLinker;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const SANDBOX_API = '/api/v1/sandbox';

const DEMO_API = '/api/v1/demo';

/**
 * Seeds the blueprints and the demo texts, enables the bearer token mode (the session endpoints answer with a token, so the tests need no cookie
 * session) and gives every blueprint a small hand-made template tenant, so the provisioning tests clone a snapshot without running the twelve month domain
 * seeders. A holding linker that records its call replaces the real one.
 */
function sandboxSetUp(object $test): void
{
    config(['auth.token_mode.enabled' => true, 'mail.default' => 'array']);
    (new SandboxProvisioningReferenceSeeder)->run();

    $test->production = Tenant::create(['name' => 'Produzione SA', 'legal_name' => 'Produzione SA', 'country' => 'CH', 'default_currency' => 'CHF', 'iban' => 'CH9300762011623852957']);
    $test->admin = treasuryActor($test, 'admin', $test->production);

    foreach (DemoSeedBlueprint::query()->where('is_active', true)->get() as $blueprint) {
        if (! $blueprint->isHolding()) {
            sandboxFakeTemplate($blueprint);
        }
    }

    $test->linked = [];
    app()->bind(DemoHoldingLinker::class, fn (): DemoHoldingLinker => new class($test) implements DemoHoldingLinker
    {
        public function __construct(private readonly object $test) {}

        public function link(Tenant $parent, Tenant $subsidiary, DemoSeedBlueprint $holding, CarbonImmutable $anchorDate): array
        {
            $this->test->linked = [$parent->id, $subsidiary->id];

            return ['ownership_percent' => 100, 'intercompany_invoices' => 3];
        }
    });
}

/**
 * A template tenant of three customers and three suppliers, flagged as a template, with its persona users, bound to the blueprint.
 */
function sandboxFakeTemplate(DemoSeedBlueprint $blueprint): DemoSeedBlueprint
{
    $tenants = app(SandboxTenantFactory::class);
    $tenantId = (string) Str::uuid7();
    $tenant = $tenants->createFromProfile($tenantId, $blueprint, ['role' => SandboxContext::ROLE_TEMPLATE, 'blueprint_code' => $blueprint->code]);
    $personas = $tenants->createPersonas($tenantId, [$tenant], 'it', 'Template');

    treasuryInTenant($tenant, function () use ($tenant): void {
        foreach (range(1, 6) as $n) {
            Contact::create([
                'tenant_id' => $tenant->id,
                'type' => $n <= 3 ? 'customer' : 'supplier',
                'company_name' => 'Azienda Reale '.$n,
                'email' => "contatto{$n}@azienda-reale.example",
                'phone' => '+41 91 800 00 0'.$n,
                'iban' => 'CH9300762011623852957',
            ]);
        }
    });

    $blueprint->forceFill([
        'template_tenant_id' => $tenantId,
        'template_built_at' => now(),
        'template_build_ms' => 10,
        'template_report' => ['rows' => 6, 'domains' => ['contacts' => 6], 'persona_user_ids' => array_map(static fn (array $persona): string => $persona['user_id'], $personas)],
    ])->save();

    return $blueprint->refresh();
}

/**
 * Launches a public demo through the API and returns the response data (with the access token).
 *
 * @return array<string, mixed>
 */
function sandboxLaunch(object $test, string $code = DemoBlueprintCatalog::CODE_CH, string $locale = 'it'): array
{
    $response = $test->postJson(DEMO_API.'/environments', ['blueprint_code' => $code, 'locale' => $locale])->assertStatus(202);

    return (array) $response->json('data');
}

/**
 * Signs a user in the tenant, as the SPA does after a login.
 */
function sandboxActAs(object $test, User $user, string $tenantId): void
{
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', $tenantId);
    app(SandboxContext::class)->forget();
    app(TenantContext::class)->setTenant(Tenant::query()->findOrFail($tenantId));
}

function sandboxPersonaUser(SandboxEnvironment $environment, string $persona): User
{
    return User::query()->findOrFail((string) $environment->metadata['personas'][$persona]['user_id']);
}

function sandboxContactCount(string $tenantId): int
{
    return (int) DB::table('contacts')->where('tenant_id', $tenantId)->count();
}

function sandboxUseRealLinker(): void
{
    app()->bind(DemoHoldingLinker::class, HoldingGroupLinker::class);
}
