<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Modules\Procurement\Contracts\SupplierPaymentEligibilityInterface;

/**
 * Default guard: no supplier master module is bound, so every supplier may be paid.
 */
final class NullSupplierPaymentEligibility implements SupplierPaymentEligibilityInterface
{
    public function check(string $supplierId): array
    {
        return ['blocking' => [], 'warnings' => []];
    }
}
