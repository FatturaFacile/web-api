<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

use Carbon\CarbonImmutable;

/**
 * One calculated line: the part of a supply that falls in one rate interval.
 */
final readonly class TreatmentLine
{
    public function __construct(
        public CarbonImmutable $periodStart,
        public CarbonImmutable $periodEnd,
        public int $days,
        public int $units,
        public string $vatCode,
        public string $ratePercent,
        public string $netAmount,
        public string $vatAmount,
        public string $grossAmount,
        public ?string $estvFormCode,
        public ?string $sdiNaturaCode,
        public string $allocationShare,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'period_start' => $this->periodStart->toDateString(),
            'period_end' => $this->periodEnd->toDateString(),
            'days' => $this->days,
            'allocation_units' => $this->units,
            'allocation_share' => $this->allocationShare,
            'vat_code' => $this->vatCode,
            'rate_percent' => $this->ratePercent,
            'net_amount' => $this->netAmount,
            'vat_amount' => $this->vatAmount,
            'gross_amount' => $this->grossAmount,
            'estv_form_code_ch' => $this->estvFormCode,
            'sdi_natura_code_it' => $this->sdiNaturaCode,
        ];
    }
}
