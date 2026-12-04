<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Services;

use Modules\GrantsInnovation\Domain\Enums\GseStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;

/**
 * Annual F24 quotas of a tax credit (equal quotas, the rounding residue on the last one) and the lock rule: the credit cannot be compensated before the
 * interconnection of the asset is verified and both the GSE ex-post communication has been submitted and the auditor has certified the investment.
 */
final class F24QuotaPlanner
{
    /**
     * @return list<array{installment_year: int, installment_number: int, amount: float}>
     */
    public function split(float $total, int $installments, int $firstYear): array
    {
        if ($installments < 1) {
            throw GrantsDomainException::because('installments_invalid');
        }

        $base = floor($total * 100 / $installments) / 100;
        $quotas = [];
        $allocated = 0.0;

        for ($number = 1; $number <= $installments; $number++) {
            $amount = $number === $installments ? round($total - $allocated, 2) : round($base, 2);
            $allocated = round($allocated + $amount, 2);
            $quotas[] = ['installment_year' => $firstYear + $number - 1, 'installment_number' => $number, 'amount' => $amount];
        }

        return $quotas;
    }

    public function unlocked(bool $interconnectionVerified, GseStatus $exPostStatus, bool $auditorCertified): bool
    {
        return $interconnectionVerified
            && $auditorCertified
            && in_array($exPostStatus, [GseStatus::Submitted, GseStatus::Accepted], true);
    }
}
