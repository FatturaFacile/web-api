<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

/**
 * Withholding tax on an income: the rate in percent, the tax amount and the legal basis (a stable code the client translates).
 */
final readonly class WithholdingResult
{
    public function __construct(
        public string $ratePercent,
        public string $amount,
        public string $basisCode,
    ) {}

    /**
     * @return array{rate_percent: string, amount: string, basis_code: string}
     */
    public function toArray(): array
    {
        return ['rate_percent' => $this->ratePercent, 'amount' => $this->amount, 'basis_code' => $this->basisCode];
    }
}
