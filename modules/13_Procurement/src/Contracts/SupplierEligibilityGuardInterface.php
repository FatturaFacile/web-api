<?php

declare(strict_types=1);

namespace Modules\Procurement\Contracts;

use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Procurement\Models\PurchaseOrder;

/**
 * The supplier compliance gate seen from purchasing (Mod 043): before an order is created, approved or issued to the
 * supplier, the guard checks the qualification status, the mandatory certifications and the vendor rating against the
 * policy of the company. Without the supplier master module nothing is checked.
 */
interface SupplierEligibilityGuardInterface
{
    public const string StageCreate = 'create';

    public const string StageApprove = 'approve';

    public const string StageIssue = 'issue';

    /**
     * @param  self::Stage*  $stage
     * @return list<string> reason codes of the checks that only warn (the policy of the stage is "warn")
     *
     * @throws ProcurementRuleViolation when the policy of the stage blocks the order and no override covers it
     */
    public function check(PurchaseOrder $order, string $stage): array;
}
