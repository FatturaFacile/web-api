<?php

declare(strict_types=1);

use App\Models\Tenant;
use Illuminate\Support\Str;
use Modules\Controlling\Models\AnalyticalCostCenter;
use Modules\Controlling\Models\AnalyticalLedgerEntry;

require_once __DIR__.'/../Intercompany/IntercompanySupport.php';

const TP_API = '/api/v1/transfer-pricing';
const RC_API = '/api/v1/responsibility-centers';

/**
 * Builders of the responsibility center and transfer pricing tests (Mod 226): the intercompany group of the intercompany tests (the parent is the
 * provider of the services, the Italian subsidiary the recipient), an accountant of the parent, shared cost centers with their costs, and agreements
 * driven through the API.
 */
function tpSetUp(object $test, string $role = 'accountant'): void
{
    icGroupSetUp($test);
    $test->provider = $test->parent;
    $test->recipient = $test->italia;

    if ($role !== 'accountant') {
        $test->actor = icUser($test->provider, $role);
        icActAs($test->actor, $test->provider);
    } else {
        $test->actor = $test->accountant;
    }
}

function tpCostCenter(Tenant $tenant, string $code, string $type = 'auxiliary_service'): AnalyticalCostCenter
{
    return AnalyticalCostCenter::withoutGlobalScopes()->create(['tenant_id' => $tenant->id, 'code' => $code, 'name' => 'Center '.$code, 'center_type' => $type]);
}

/**
 * A cost (or revenue) of the analytical ledger of an entity.
 */
function tpLedger(Tenant $tenant, AnalyticalCostCenter $center, string $amount, string $description, string $nature = 'fixed_overhead', string $date = '2027-03-10'): AnalyticalLedgerEntry
{
    return AnalyticalLedgerEntry::withoutGlobalScopes()->create([
        'tenant_id' => $tenant->id,
        'posting_date' => $date,
        'fiscal_year' => (int) substr($date, 0, 4),
        'fiscal_month' => (int) substr($date, 5, 2),
        'source_type' => $nature === 'revenue' ? 'sales_invoice' : 'purchase_invoice',
        'nature_type' => $nature,
        'cost_center_id' => $center->id,
        'amount' => $amount,
        'description' => $description,
    ]);
}

/**
 * Payload of a cost plus agreement of the provider with the Italian subsidiary.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function tpAgreementPayload(object $test, AnalyticalCostCenter $center, array $overrides = []): array
{
    return array_merge([
        'group_id' => $test->group->id,
        'recipient_tenant_id' => $test->recipient->id,
        'recipient_contact_id' => $test->italiaAsCustomer->id,
        'contract_code' => 'IC-'.Str::upper(Str::random(5)),
        'title' => 'Group IT and management services',
        'service_category' => 'MANAGEMENT_FEES',
        'tp_method' => 'COST_PLUS',
        'markup_percentage' => 5,
        'allocation_driver' => 'HEADCOUNT',
        'driver_certified_values' => ['value' => 20, 'certified_by' => 'HR controller', 'certified_at' => '2027-01-05'],
        'shared_cost_center_ids' => [$center->id],
        'currency' => 'EUR',
        'vat_rate' => 0,
        'jurisdiction_axis' => 'DOMESTIC',
        'effective_from' => '2027-01-01',
    ], $overrides);
}

/**
 * An active agreement; the benefit test is verified on request. Returns its id.
 *
 * @param  array<string, mixed>  $overrides
 */
function tpAgreement(object $test, AnalyticalCostCenter $center, array $overrides = [], bool $verified = true): string
{
    $id = (string) $test->postJson(TP_API.'/agreements', tpAgreementPayload($test, $center, $overrides))->assertCreated()->json('data.id');
    $test->postJson(TP_API.'/agreements/'.$id.'/activate')->assertOk()->assertJsonPath('data.status', 'ACTIVE');

    if ($verified) {
        $keys = ['service_actually_rendered', 'commercial_benefit_demonstrated', 'no_duplicate_service', 'no_shareholder_activity', 'cost_base_documented', 'driver_certified', 'arm_length_markup_documented'];
        $test->postJson(TP_API.'/agreements/'.$id.'/benefit-test', [
            'verified' => true,
            'description' => 'IT and administration services rendered to the subsidiary.',
            'checklist' => array_map(static fn (string $key): array => ['key' => $key, 'checked' => true], $keys),
        ])->assertOk()->assertJsonPath('data.benefit_test_verified', true);
    }

    return $id;
}

/**
 * The three costs of the reference scenario: eligible 1000.00, shareholder 400.00 (board of the parent), pass-through 200.00.
 */
function tpScenarioCosts(object $test, AnalyticalCostCenter $center): void
{
    tpLedger($test->provider, $center, '1000.00', 'IT support and administration');
    tpLedger($test->provider, $center, '400.00', 'Board meeting of the parent company');
    tpLedger($test->provider, $center, '200.00', 'Cloud licences pass-through, rebilled at cost');
}

/**
 * @return array<string, mixed>
 */
function tpRunPayload(string ...$agreementIds): array
{
    return ['period_start' => '2027-03-01', 'period_end' => '2027-03-31', 'period_kind' => 'MONTHLY', 'agreement_ids' => array_values($agreementIds)];
}
