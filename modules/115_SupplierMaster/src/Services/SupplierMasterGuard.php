<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Modules\Procurement\Contracts\SupplierEligibilityGuardInterface;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Domain\Enums\BlockMode;

/**
 * The purchase order gate: creation, approval and issuance of an order are refused (or only warned, by the policy of the
 * company) when the supplier is suspended or blacklisted, misses a mandatory certification or is rated below the
 * minimum. An active override, granted with a reason, lets the order through; every block and every use of an override is
 * written to the audit ledger.
 */
final readonly class SupplierMasterGuard implements SupplierEligibilityGuardInterface
{
    public function __construct(
        private SupplierEligibilityService $eligibility,
        private SupplierMasterAudit $audit,
    ) {}

    public function check(PurchaseOrder $order, string $stage): array
    {
        $supplier = Supplier::query()->find($order->supplier_id);

        if ($supplier === null) {
            return [];
        }

        $evaluation = $this->eligibility->evaluate($supplier, $stage);

        if ($evaluation['issues'] === []) {
            return [];
        }

        $codes = array_values(array_unique(array_map(static fn (array $issue): string => $issue['code'], $evaluation['issues'])));

        if ($evaluation['mode'] === BlockMode::Warn->value) {
            return $codes;
        }

        if ($evaluation['override'] !== null) {
            $this->audit->record('PO_SUPPLIER_OVERRIDE_USED', $order, null, ['stage' => $stage, 'reasons' => $codes, 'override_id' => $evaluation['override']['id'], 'justification' => $evaluation['override']['reason']]);

            return $codes;
        }

        $this->audit->record('PO_BLOCKED_BY_SUPPLIER_COMPLIANCE', $order, null, ['stage' => $stage, 'reasons' => $codes]);

        throw new ProcurementRuleViolation('The supplier does not meet the purchasing requirements ('.implode(', ', $codes).'); the order cannot be '.($stage === 'create' ? 'created' : ($stage === 'approve' ? 'approved' : 'issued')).'.', 'supplier_id');
    }
}
