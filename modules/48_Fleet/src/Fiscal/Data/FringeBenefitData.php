<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Data;

/**
 * Monthly fringe benefit of an employee for a company vehicle: the taxable amount before and after the employee contribution.
 */
final readonly class FringeBenefitData
{
    /**
     * @param  array<string, mixed>  $details  The figures behind the result (tariff, kilometres, regime), kept for the audit.
     */
    public function __construct(
        public string $jurisdiction,
        public string $currency,
        public string $regime,
        public string $baseAmount,
        public string $percentage,
        public string $grossBenefit,
        public string $employeeWithholding,
        public string $netBenefit,
        public string $vatPrivateShare,
        public int $assignedDays,
        public int $daysInMonth,
        public array $details = [],
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'jurisdiction' => $this->jurisdiction,
            'currency' => $this->currency,
            'regime' => $this->regime,
            'base_amount' => $this->baseAmount,
            'percentage' => $this->percentage,
            'gross_benefit' => $this->grossBenefit,
            'employee_withholding' => $this->employeeWithholding,
            'net_benefit' => $this->netBenefit,
            'vat_private_share' => $this->vatPrivateShare,
            'assigned_days' => $this->assignedDays,
            'days_in_month' => $this->daysInMonth,
            'details' => $this->details,
        ];
    }
}
