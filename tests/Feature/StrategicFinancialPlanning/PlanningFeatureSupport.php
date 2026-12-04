<?php

declare(strict_types=1);

use App\Models\Tenant;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const SFPF_API = '/api/v1/financial-plans';

/**
 * An Italian company with an open fiscal calendar and an accountant signed in (treasury support) and a second company.
 */
function sfpfSetUp(object $test): void
{
    treasurySetUp($test);
}

/**
 * @return array<string, float>
 */
function sfpfOpening(): array
{
    return [
        'cash' => 400000, 'receivables' => 900000, 'inventory' => 500000, 'fixed_assets_net' => 1500000, 'payables' => 700000, 'vat_payable' => 50000,
        'tax_payable' => 30000, 'provision' => 200000, 'term_debt' => 800000, 'share_capital' => 100000, 'legal_reserves' => 20000, 'current_result' => 60000,
        'ltm_revenue' => 12000000, 'ltm_cogs' => 7800000, 'ltm_personnel' => 2400000, 'ltm_opex' => 1200000, 'credit_line_limit' => 500000,
        'overdue_fiscal_social_debt' => 20000,
    ];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function sfpfPlanPayload(array $overrides = []): array
{
    return array_merge(['name' => 'Piano 2027-2029', 'opening_source' => 'manual', 'opening' => sfpfOpening(), 'start_month' => '2027-01-01'], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function sfpfCreatePlan(object $test, array $overrides = []): array
{
    return $test->postJson(SFPF_API, sfpfPlanPayload($overrides))->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $plan
 */
function sfpfScenarioId(array $plan, string $kind): string
{
    foreach ($plan['scenarios'] as $scenario) {
        if ($scenario['kind'] === $kind) {
            return (string) $scenario['id'];
        }
    }

    throw new RuntimeException("No {$kind} scenario");
}

function sfpfSwissTenant(): Tenant
{
    return Tenant::create(['name' => 'Tresor Alpha', 'legal_name' => 'Tresor Alpha AG', 'country' => 'CH', 'default_currency' => 'CHF']);
}

/**
 * The content of a binary response written to a temporary file, for the readers that need a path.
 */
function sfpfTempFile(string $content): string
{
    $path = tempnam(sys_get_temp_dir(), 'sfpf');
    file_put_contents($path, $content);

    return $path;
}
