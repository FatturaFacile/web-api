<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\JobCostAllocation\Domain\Enums\CostTier;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Models\CostAllocationPool;

/**
 * Demo data of the job cost allocation module (Mod 204), for every existing company that has no overhead pool yet: a workshop pool spread by machine hours
 * (falling back to direct labour hours), a purchasing office pool spread by purchased material value and a general and administrative pool spread by the
 * production value of the job. The account prefixes are examples of a chart of accounts and are meant to be adapted. Idempotent. Not part of TestingSeeder.
 */
final class JobCostAllocationDemoSeeder extends Seeder
{
    public function run(): void
    {
        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (CostAllocationPool::query()->exists()) {
            return;
        }

        $italian = $tenant->country !== 'CH';

        $pools = [
            [
                'code' => 'WORKSHOP',
                'name' => $italian ? 'Pool Costi Officina' : 'Werkstatt-Kostenpool',
                'description' => $italian ? 'Costi di officina ripartiti per ore macchina dirette, in subordine per ore uomo dirette.' : 'Werkstattkosten nach direkten Maschinenstunden, ersatzweise nach direkten Arbeitsstunden.',
                'cost_tier' => CostTier::IndustrialOverhead,
                'driver_type' => DriverType::MachineHours,
                'fallback_driver_type' => DriverType::DirectLaborHours,
                'source_account_codes' => ['6100*'],
            ],
            [
                'code' => 'PURCHASING',
                'name' => $italian ? 'Pool Ufficio Acquisti' : 'Pool Einkauf',
                'description' => $italian ? 'Costi dell’ufficio acquisti ripartiti per valore dei materiali acquistati.' : 'Kosten der Einkaufsabteilung nach Wert des beschafften Materials.',
                'cost_tier' => CostTier::IndustrialOverhead,
                'driver_type' => DriverType::DirectMaterialCost,
                'fallback_driver_type' => null,
                'source_account_codes' => ['6200*'],
            ],
            [
                'code' => 'GENERAL_ADMIN',
                'name' => $italian ? 'Pool Spese Generali Amministrative' : 'Pool Allgemeine Verwaltungskosten',
                'description' => $italian ? 'Spese generali e amministrative ripartite per valore della produzione di commessa.' : 'Allgemeine Verwaltungskosten nach Produktionswert des Auftrags.',
                'cost_tier' => CostTier::GeneralAdmin,
                'driver_type' => DriverType::ProductionValue,
                'fallback_driver_type' => DriverType::DirectLaborHours,
                'source_account_codes' => ['6500*'],
            ],
        ];

        foreach ($pools as $pool) {
            CostAllocationPool::query()->create([
                'tenant_id' => (string) $tenant->id,
                'code' => $pool['code'],
                'name' => $pool['name'],
                'description' => $pool['description'],
                'cost_tier' => $pool['cost_tier']->value,
                'driver_type' => $pool['driver_type']->value,
                'fallback_driver_type' => $pool['fallback_driver_type']?->value,
                'source_account_codes' => $pool['source_account_codes'],
                'is_active' => true,
            ]);
        }
    }
}
