<?php

declare(strict_types=1);

use App\Domain\Procurement\PurchaseRequisition\Services\DelegationThresholdDomainService;
use App\Infrastructure\Procurement\Rfq\Services\ExchangeRateResolver;
use App\Models\ExchangeRate;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\DatabaseTransactions;
use Illuminate\Support\Str;
use Modules\Workflow\Models\ApprovalMatrix;
use Modules\Workflow\Models\ApprovalMatrixTier;
use Modules\Workflow\Services\ApprovalMatrixEvaluatorService;

uses(DatabaseTransactions::class);

/**
 * Matrix for purchase orders whose tiers are written in the given currency: department head, CFO above 5'000.
 */
function currencyMatrix(Tenant $tenant, ?string $currency): ApprovalMatrix
{
    $matrix = ApprovalMatrix::create([
        'id' => (string) Str::uuid7(),
        'tenant_id' => $tenant->id,
        'code' => 'PO-CCY-'.($currency ?? 'NONE'),
        'name' => 'Currency matrix',
        'target_entity_type' => 'purchase_order',
        'priority' => 100,
        'is_active' => true,
    ]);

    foreach ([[1, 'department_manager', null, false], [2, 'cfo', '5000', false]] as [$level, $value, $min, $inclusive]) {
        ApprovalMatrixTier::create([
            'id' => (string) Str::uuid7(),
            'tenant_id' => $tenant->id,
            'approval_matrix_id' => $matrix->id,
            'tier_level' => $level,
            'approver_type' => 'role',
            'approver_value' => $value,
            'approval_type' => 'or_parallel',
            'threshold_min' => $min,
            'threshold_max' => null,
            'threshold_min_inclusive' => $inclusive,
            'currency' => $currency,
        ]);
    }

    return $matrix;
}

beforeEach(function (): void {
    $this->tenant = Tenant::create(['id' => (string) Str::uuid7(), 'name' => 'Cross Border AG', 'legal_name' => 'Cross Border AG', 'status' => 'active', 'default_currency' => 'CHF']);
    app(TenantContext::class)->setTenant($this->tenant);
    ExchangeRate::create(['tenant_id' => $this->tenant->id, 'source' => 'EUR', 'target' => 'CHF', 'rate' => '0.950000', 'effective_date' => '2027-01-01']);

    $this->approvers = fn (array $attributes): array => array_column(
        app(ApprovalMatrixEvaluatorService::class)->simulate((string) $this->tenant->id, 'purchase_order', $attributes)['tiers'],
        'approver_value'
    );
});

test('an EUR document is converted into the CHF currency of the tier before the thresholds are compared', function (): void {
    currencyMatrix($this->tenant, 'CHF');

    // 5'300 EUR * 0.95 = 5'035 CHF: above the 5'000 CHF threshold, the CFO joins.
    expect(($this->approvers)(['amount' => '5300', 'currency' => 'EUR']))->toBe(['department_manager', 'cfo'])
        // 5'200 EUR * 0.95 = 4'940 CHF: below, although the raw amount is above 5'000.
        ->and(($this->approvers)(['amount' => '5200', 'currency' => 'EUR']))->toBe(['department_manager'])
        // CHF documents are compared as they are.
        ->and(($this->approvers)(['amount' => '5000.01', 'currency' => 'CHF']))->toBe(['department_manager', 'cfo']);
});

test('a EUR tier compares a CHF document after converting with the inverse rate', function (): void {
    ExchangeRate::create(['tenant_id' => $this->tenant->id, 'source' => 'CHF', 'target' => 'EUR', 'rate' => '1.050000', 'effective_date' => '2027-01-01']);
    currencyMatrix($this->tenant, 'EUR');

    // 4'800 CHF * 1.05 = 5'040 EUR > 5'000 EUR.
    expect(($this->approvers)(['amount' => '4800', 'currency' => 'CHF']))->toBe(['department_manager', 'cfo'])
        // 4'700 CHF * 1.05 = 4'935 EUR.
        ->and(($this->approvers)(['amount' => '4700', 'currency' => 'CHF']))->toBe(['department_manager']);
});

test('tiers without a currency keep comparing the functional amount', function (): void {
    currencyMatrix($this->tenant, null);

    expect(($this->approvers)(['amount' => '5200', 'currency' => 'EUR']))->toBe(['department_manager', 'cfo'])
        ->and(($this->approvers)(['amount' => '5200', 'amount_functional' => '4940', 'currency' => 'EUR']))->toBe(['department_manager']);
});

test('the delegation threshold service converts the requisition amount into the currency of each tier', function (): void {
    $service = new DelegationThresholdDomainService(new ExchangeRateResolver);
    $tiers = [
        ['level' => 1, 'approver_type' => 'role', 'approver_value' => 'department_manager', 'threshold_min' => '0', 'threshold_max' => null, 'currency' => 'CHF'],
        ['level' => 2, 'approver_type' => 'role', 'approver_value' => 'cfo', 'threshold_min' => '5000.01', 'threshold_max' => null, 'currency' => 'CHF'],
    ];

    $above = $service->resolveMatchingTiers('5300', 'EUR', $tiers, (string) $this->tenant->id);
    $below = $service->resolveMatchingTiers('5200', 'EUR', $tiers, (string) $this->tenant->id);

    expect(array_map(static fn ($tier): string => $tier->approverValue, $above))->toBe(['department_manager', 'cfo'])
        ->and(array_map(static fn ($tier): string => $tier->approverValue, $below))->toBe(['department_manager'])
        ->and($above[0]->currency)->toBe('CHF');

    // Without a tenant (or exchange rates) the amounts are compared as given, like before.
    $legacy = (new DelegationThresholdDomainService)->resolveMatchingTiers('5200', 'EUR', $tiers);
    expect(array_map(static fn ($tier): string => $tier->approverValue, $legacy))->toBe(['department_manager', 'cfo']);
});
