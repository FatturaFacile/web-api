<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Modules\Procurement\Contracts\SupplierPaymentEligibilityInterface;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Domain\Enums\BlockMode;

/**
 * The payment gate of the certificate vault: expired or missing mandatory certifications (and a suspended or blacklisted
 * supplier) stop payments when the "payment" stage of the company policy is "block", only warn when it is "warn". An active
 * override that covers the payment stage lets the payment through; every block and every use of an override is audited.
 */
final readonly class SupplierPaymentGuard implements SupplierPaymentEligibilityInterface
{
    public const string Stage = 'payment';

    public function __construct(
        private SupplierEligibilityService $eligibility,
        private SupplierMasterAudit $audit,
    ) {}

    public function check(string $supplierId): array
    {
        $supplier = Supplier::query()->find($supplierId);

        if ($supplier === null) {
            return ['blocking' => [], 'warnings' => []];
        }

        $evaluation = $this->eligibility->evaluate($supplier, self::Stage);

        if ($evaluation['issues'] === []) {
            return ['blocking' => [], 'warnings' => []];
        }

        $codes = array_values(array_unique(array_map(static fn (array $issue): string => $issue['code'].(isset($issue['document_type']) ? ':'.$issue['document_type'] : ''), $evaluation['issues'])));

        if ($evaluation['mode'] === BlockMode::Warn->value) {
            return ['blocking' => [], 'warnings' => $codes];
        }

        if ($evaluation['override'] !== null) {
            $this->audit->record('PAYMENT_SUPPLIER_OVERRIDE_USED', $supplier, null, ['stage' => self::Stage, 'reasons' => $codes, 'override_id' => $evaluation['override']['id'], 'justification' => $evaluation['override']['reason']]);

            return ['blocking' => [], 'warnings' => $codes];
        }

        $this->audit->record('PAYMENT_BLOCKED_BY_SUPPLIER_COMPLIANCE', $supplier, null, ['stage' => self::Stage, 'reasons' => $codes]);

        return ['blocking' => $codes, 'warnings' => []];
    }
}
