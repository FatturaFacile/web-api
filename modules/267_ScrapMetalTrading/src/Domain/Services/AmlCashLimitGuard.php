<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Domain\Services;

use DomainException;
use Modules\ScrapMetalTrading\Domain\ValueObjects\CashThresholdPolicy;

final class AmlCashLimitGuard
{
    public function assertCompliant(string $paymentMethod, float $amount, string $currency): void
    {
        if (strtoupper($paymentMethod) !== 'CASH') {
            return;
        }

        $policy = CashThresholdPolicy::forCurrency($currency);

        if ($amount > $policy->maxCashAmount) {
            throw new DomainException(
                sprintf(
                    'AML cash limit exceeded: %.2f %s exceeds statutory threshold of %.2f %s (%s).',
                    $amount,
                    $policy->currency,
                    $policy->maxCashAmount,
                    $policy->currency,
                    $policy->statutoryReference,
                )
            );
        }
    }
}
