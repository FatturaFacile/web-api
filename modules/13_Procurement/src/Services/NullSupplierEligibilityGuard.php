<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Modules\Procurement\Contracts\SupplierEligibilityGuardInterface;
use Modules\Procurement\Models\PurchaseOrder;

/**
 * Default guard: no supplier master module is bound, so every supplier is eligible.
 */
final class NullSupplierEligibilityGuard implements SupplierEligibilityGuardInterface
{
    public function check(PurchaseOrder $order, string $stage): array
    {
        return [];
    }
}
