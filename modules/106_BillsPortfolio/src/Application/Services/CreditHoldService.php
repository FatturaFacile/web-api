<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use Illuminate\Support\Str;
use Modules\Invoicing\Models\CustomerCreditProfile;

/**
 * The commercial credit block of a customer (Mod 028, customer credit profile): the profile is put on hold with the reason, so the sales orders of the
 * customer stop at the credit check. Lifting the hold stays with the credit managers (the sales credit hold release).
 */
final class CreditHoldService
{
    /**
     * @return bool whether the customer is on hold now
     */
    public function block(string $tenantId, string $customerId, string $reason): bool
    {
        $profile = CustomerCreditProfile::query()->firstOrCreate(
            ['tenant_id' => $tenantId, 'customer_id' => $customerId],
            ['id' => (string) Str::uuid7(), 'credit_limit' => '0', 'credit_status' => 'good', 'risk_rating' => 'low', 'is_credit_hold' => false]
        );

        $profile->forceFill([
            'is_credit_hold' => true,
            'credit_status' => 'blocked',
            'risk_rating' => 'critical',
            'hold_reason' => $reason,
        ])->save();

        return true;
    }
}
