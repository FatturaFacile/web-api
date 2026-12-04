<?php

declare(strict_types=1);

namespace Tests\Support\SandboxProvisioning;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Database\Seeders\SandboxProvisioning\DemoBlueprintCatalog;
use Database\Seeders\VatCodeSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\DomainSeederCatalog;

/**
 * Builds a fresh demo tenant (country CH or IT, with the seven persona users as members) and runs the domain seeders of the catalog on it, the way the
 * template builder does. The anchor date is fixed so the history does not depend on the clock.
 */
final class DemoSeedScenario
{
    public const string ANCHOR = '2026-12-03';

    /**
     * @param  array<string, string>|null  $sharedPersonas  persona code => user id, to make the same users members of several tenants
     * @return array{tenant: Tenant, context: DemoSeedContext, rows: array<string, int>}
     */
    public static function seed(string $country, ?string $anchor = null, ?array $sharedPersonas = null): array
    {
        (new VatCodeSeeder)->run();

        $definition = collect(DemoBlueprintCatalog::definitions())->firstWhere('country_code', $country);
        $profile = $definition['company_profile'];
        $tenantId = (string) Str::uuid7();
        DB::table('tenants')->insert([
            'id' => $tenantId,
            'name' => $profile['name'].' '.substr($tenantId, -6),
            'legal_name' => $profile['legal_name'],
            'country' => $country,
            'default_currency' => $profile['default_currency'],
            'iban' => $profile['iban'],
            'qr_iban' => $profile['qr_iban'] ?? null,
            'vat_number' => $profile['vat_number'] ?? null,
            'uid_number' => $profile['uid_number'] ?? null,
            'fiscal_code' => $profile['fiscal_code'] ?? null,
            'sdi_code' => $profile['sdi_code'] ?? null,
            'pec_email' => $profile['pec_email'] ?? null,
            'status' => 'active',
            'settings' => '{}',
            'created_at' => now(),
            'updated_at' => now(),
        ]);

        $personas = $sharedPersonas ?? [];
        foreach (['CEO', 'CFO', 'SalesAgent', 'WarehouseManager', 'HRManager', 'ExternalAccountant', 'Employee'] as $persona) {
            $userId = $personas[$persona] ?? (string) Str::uuid7();
            if (! isset($personas[$persona])) {
                DB::table('users')->insert(['id' => $userId, 'name' => $persona.' Demo', 'email' => strtolower($persona).'-'.substr($tenantId, -6).'@sandbox.invalid', 'password' => 'x', 'locale' => 'it', 'created_at' => now(), 'updated_at' => now()]);
            }
            DB::table('tenant_user')->insert(['id' => (string) Str::uuid7(), 'tenant_id' => $tenantId, 'user_id' => $userId, 'role' => $persona === 'CEO' ? 'owner' : 'admin', 'created_at' => now(), 'updated_at' => now()]);
            $personas[$persona] = $userId;
        }

        $tenant = Tenant::query()->findOrFail($tenantId);
        $context = new DemoSeedContext($tenant, new DemoSeedBlueprint($definition), CarbonImmutable::parse($anchor ?? self::ANCHOR), $personas);
        $rows = [];

        app(TenantContext::class)->runWithTenant($tenant, static function () use ($context, &$rows): void {
            foreach (DomainSeederCatalog::classes() as $class) {
                $seeder = new $class;
                if ($seeder->supports($context)) {
                    $rows[$seeder->code()] = $seeder->seed($context);
                }
            }
        });

        return ['tenant' => $tenant, 'context' => $context, 'rows' => $rows];
    }

    /**
     * Row counts of every table the tenant owns rows in, for the determinism checks.
     *
     * @return array<string, int>
     */
    public static function footprint(string $tenantId): array
    {
        $counts = [];
        foreach (['invoices', 'invoice_items', 'payments', 'passive_invoices', 'journal_entries', 'journal_lines', 'bank_statement_lines', 'hr_employees', 'payroll_payslips', 'contacts', 'products', 'mfg_production_orders', 'projects'] as $table) {
            $counts[$table] = DB::table($table)->where('tenant_id', $tenantId)->count();
        }
        $counts['sum_gross'] = (int) round((float) DB::table('invoices')->where('tenant_id', $tenantId)->sum('total_gross') * 100);
        $counts['sum_journal'] = (int) round((float) DB::table('journal_entries')->where('tenant_id', $tenantId)->sum('total_amount') * 100);

        return $counts;
    }
}
