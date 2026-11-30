<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\SoftwareMspOperations\Models\SlaPolicyMatrix;
use Modules\SoftwareMspOperations\Models\SlaPolicyTier;

/**
 * Default SLA matrix of the software house / MSP operations (Mod 281) for every company that has none: the P1-P4 first response and resolution targets and
 * penalties of config/msp_operations.php, on business hours, with the clock stopped while the ticket waits for the customer. Idempotent: matched by code.
 * The multiplier presets (after hours, weekend, holiday, urgent) are the defaults of a new contract, kept in the same config.
 */
final class MspDefaultsSeeder extends Seeder
{
    public const string STANDARD_CODE = 'STANDARD';

    public function run(): void
    {
        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, function (): void {
                $matrix = SlaPolicyMatrix::query()->where('code', self::STANDARD_CODE)->first();

                if ($matrix !== null) {
                    return;
                }

                $matrix = SlaPolicyMatrix::query()->create([
                    'code' => self::STANDARD_CODE,
                    'name' => 'Standard MSP SLA',
                    'description' => 'First response and resolution targets by priority P1-P4, measured in business hours; the clock stops while the ticket waits for the customer.',
                    'uses_business_hours' => true,
                    'warning_percent' => (int) config('msp_operations.sla.warning_percent'),
                    'pause_statuses' => (array) config('msp_operations.sla.pause_statuses'),
                    'penalty_cap_percent' => config('msp_operations.sla.penalty_cap_percent'),
                    'is_default' => ! SlaPolicyMatrix::query()->where('is_default', true)->exists(),
                    'is_active' => true,
                ]);

                foreach ((array) config('msp_operations.default_sla_tiers') as $priority => $tier) {
                    SlaPolicyTier::query()->create([
                        'sla_policy_matrix_id' => (string) $matrix->id,
                        'priority' => (string) $priority,
                        'frt_minutes' => (int) $tier['frt_minutes'],
                        'resolution_minutes' => (int) $tier['resolution_minutes'],
                        'penalty_type' => (string) $tier['penalty_type'],
                        'penalty_value' => (string) $tier['penalty_value'],
                    ]);
                }
            });
        }
    }
}
