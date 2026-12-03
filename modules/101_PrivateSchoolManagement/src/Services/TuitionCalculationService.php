<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Services;

use Carbon\CarbonImmutable;
use Modules\PrivateSchoolManagement\Models\SchoolTuitionInstallment;
use Modules\PrivateSchoolManagement\Models\StudentEnrollmentContract;
use Modules\PrivateSchoolManagement\Models\StudentGuardian;

class TuitionCalculationService
{
    public const int IT_STAMP_DUTY_THRESHOLD_CENTS = 7747;

    public const int IT_STAMP_DUTY_AMOUNT_CENTS = 200;

    /**
     * Calculate net annual tuition in cents.
     */
    public function calculateNetAnnualTotalCents(
        int $annualTuitionCents,
        int $siblingDiscountCents,
        int $scholarshipCents,
        int $boardingPackageCents,
        int $optionalServicesCents,
    ): int {
        $gross = $annualTuitionCents + $boardingPackageCents + $optionalServicesCents;
        $discounts = $siblingDiscountCents + $scholarshipCents;

        return max(0, $gross - $discounts);
    }

    /**
     * Compute virtual stamp duty (imposta di bollo) for Italy Art. 10 n. 20 invoices above EUR 77.47.
     */
    public function computeStampDutyCents(int $amountCents, string $fiscalRegime): int
    {
        if (strtoupper($fiscalRegime) === 'IT' && $amountCents > self::IT_STAMP_DUTY_THRESHOLD_CENTS) {
            return self::IT_STAMP_DUTY_AMOUNT_CENTS;
        }

        return 0;
    }

    public function resolveVatExemptionCode(string $fiscalRegime): string
    {
        return strtoupper($fiscalRegime) === 'CH' ? 'CH_ART21_LIVA' : 'IT_ART10_N20';
    }

    /**
     * Generate installment schedule for a contract, splitting across guardians by allocation percentage.
     *
     * @param  array<int, StudentGuardian>  $guardians
     * @return array<int, SchoolTuitionInstallment>
     */
    public function generateInstallments(
        StudentEnrollmentContract $contract,
        array $guardians,
        CarbonImmutable $firstDueDate,
        string $paymentRail = 'sepa_sdd',
    ): array {
        $count = max(1, $contract->installment_count);
        $totalCents = $contract->net_annual_total_cents;
        $baseInstallmentCents = intdiv($totalCents, $count);
        $remainderCents = $totalCents - ($baseInstallmentCents * $count);

        if ($guardians === []) {
            $guardians = [null];
        }

        $created = [];
        $vatCode = $this->resolveVatExemptionCode($contract->fiscal_regime);

        for ($i = 1; $i <= $count; $i++) {
            $installmentTotal = $baseInstallmentCents + ($i === 1 ? $remainderCents : 0);
            $dueDate = $firstDueDate->addMonths($i - 1);

            foreach ($guardians as $guardian) {
                $ratio = $guardian instanceof StudentGuardian
                    ? ($guardian->payer_allocation_percent / 100.0)
                    : 1.0;

                $guardianAmount = (int) round($installmentTotal * $ratio);
                $stampDuty = $this->computeStampDutyCents($guardianAmount, $contract->fiscal_regime);

                $created[] = SchoolTuitionInstallment::create([
                    'tenant_id' => $contract->tenant_id,
                    'contract_id' => $contract->id,
                    'guardian_id' => $guardian?->id,
                    'installment_number' => $i,
                    'due_date' => $dueDate->toDateString(),
                    'amount_cents' => $guardianAmount,
                    'stamp_duty_cents' => $stampDuty,
                    'paid_amount_cents' => 0,
                    'status' => 'pending',
                    'payment_rail' => $paymentRail,
                    'vat_exemption_code' => $vatCode,
                    'tax_year' => (int) $dueDate->format('Y'),
                    'is_eligible_730' => strtoupper($contract->fiscal_regime) === 'IT',
                    'is_voluntary_donation' => false,
                ]);
            }
        }

        return $created;
    }
}
