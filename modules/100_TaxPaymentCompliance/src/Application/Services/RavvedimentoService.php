<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\TaxPaymentCompliance\Domain\Services\RavvedimentoOperosoCalculator;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\InterestSegment;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\RavvedimentoResult;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;
use Modules\TaxPaymentCompliance\Models\RavvedimentoOperosoCalculation;

/**
 * One-click ravvedimento operoso: the reduced sanction band of the regime in force on the due date plus the statutory legal interest, day by day across the
 * calendar years. The penalty and interest are paid with their own codici tributo (mapped from the original code); where the interest has no code of its
 * own (withholdings, IMU) it is added to the tax row.
 */
final readonly class RavvedimentoService
{
    private const string DEFAULT_PENALTY_CODE = '8911';

    public function __construct(
        private RavvedimentoOperosoCalculator $calculator,
        private TaxReferenceRepository $reference,
        private F24DelegationService $f24,
        private TenantContext $tenantContext,
    ) {}

    /**
     * @param  array<string, mixed>  $input  original_tax_code, original_tax_amount, original_due_date, planned_late_payment_date
     * @return array<string, mixed>
     */
    public function simulate(array $input): array
    {
        $entry = $this->reference->taxCode((string) $input['original_tax_code']);
        $due = CarbonImmutable::parse((string) $input['original_due_date']);
        $paid = CarbonImmutable::parse((string) $input['planned_late_payment_date']);
        $cents = Cents::from($input['original_tax_amount']);
        $regime = $this->reference->tierRules($due);
        $result = $this->calculator->calculate($cents, $due, $paid, $regime['rules'], $this->reference->legalRates());
        $penaltyCode = (string) ($entry['penalty_tax_code'] ?? self::DEFAULT_PENALTY_CODE);
        $interestCode = $entry['interest_tax_code'] === null ? null : (string) $entry['interest_tax_code'];

        return [
            'original_tax_code' => (string) $input['original_tax_code'],
            'original_tax_amount' => Cents::format($cents),
            'original_due_date' => $due->toDateString(),
            'planned_late_payment_date' => $paid->toDateString(),
            'delay_days_count' => $result->delayDays,
            'regime' => $regime['regime'],
            'base_sanction_percent' => $regime['base_percent'],
            'ravvedimento_tier' => $result->tier->value,
            'tier_rule_code' => $result->tierRuleCode,
            'reduced_penalty_percentage' => $result->reducedPenaltyPercent,
            'calculated_penalty_amount' => Cents::format($result->penaltyCents),
            'penalty_tax_code' => $penaltyCode,
            'interest_breakdown_by_year' => $this->breakdown($result),
            'calculated_interest_amount' => Cents::format($result->interestCents),
            'interest_tax_code' => $interestCode,
            'interest_added_to_tax' => $interestCode === null,
            'total_to_pay' => Cents::format($cents + $result->penaltyCents + $result->interestCents),
        ];
    }

    /**
     * @param  array<string, mixed>  $input
     */
    public function calculate(array $input, ?string $userId, ?string $f24Id = null): RavvedimentoOperosoCalculation
    {
        $data = $this->simulate($input);

        return RavvedimentoOperosoCalculation::create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'f24_id' => $f24Id,
            'original_tax_code' => $data['original_tax_code'],
            'original_tax_amount' => $data['original_tax_amount'],
            'original_due_date' => $data['original_due_date'],
            'planned_late_payment_date' => $data['planned_late_payment_date'],
            'delay_days_count' => $data['delay_days_count'],
            'regime' => $data['regime'],
            'ravvedimento_tier' => $data['ravvedimento_tier'],
            'tier_rule_code' => $data['tier_rule_code'],
            'reduced_penalty_percentage' => $data['reduced_penalty_percentage'],
            'calculated_penalty_amount' => $data['calculated_penalty_amount'],
            'penalty_tax_code' => $data['penalty_tax_code'],
            'interest_breakdown_by_year' => $data['interest_breakdown_by_year'],
            'calculated_interest_amount' => $data['calculated_interest_amount'],
            'interest_tax_code' => $data['interest_tax_code'],
            'interest_added_to_tax' => $data['interest_added_to_tax'],
            'created_by' => $userId,
        ]);
    }

    /**
     * Calculates and appends the tax, penalty and interest rows to the F24 delegation.
     *
     * @param  array<string, mixed>  $input  the simulation input plus optional `entity_code`, `installment`, `reference_year`, `reference_number`
     */
    public function applyToF24(string $f24Id, array $input, ?string $userId): ItalianF24TaxDelegation
    {
        return DB::transaction(function () use ($f24Id, $input, $userId): ItalianF24TaxDelegation {
            $f24 = $this->f24->find($f24Id);
            $calculation = $this->calculate($input, $userId, $f24->id);
            $catalog = $this->reference->catalog();

            $year = (string) ($input['reference_year'] ?? CarbonImmutable::parse((string) $input['original_due_date'])->year);
            $common = ['entity_code' => $input['entity_code'] ?? null, 'installment' => $input['installment'] ?? null, 'reference_number' => $input['reference_number'] ?? null, 'reference_year' => $year, 'ravvedimento_reference_id' => $calculation->id, 'source' => 'ravvedimento'];
            $taxCents = Cents::from($calculation->original_tax_amount) + ($calculation->interest_added_to_tax ? Cents::from($calculation->calculated_interest_amount) : 0);

            $lines = $f24->lines->map(static fn ($line): array => $line->only(['section', 'tax_code', 'entity_code', 'installment', 'reference_number', 'reference_year', 'debit_amount', 'credit_amount', 'source', 'source_id', 'tax_credit_id', 'ravvedimento_reference_id']))->values()->all();
            $lines[] = ['section' => (string) $catalog[$calculation->original_tax_code]['section'], 'tax_code' => $calculation->original_tax_code, 'debit_amount' => Cents::format($taxCents), 'credit_amount' => '0.00'] + $common;
            $lines[] = ['section' => (string) ($catalog[$calculation->penalty_tax_code]['section'] ?? 'erario'), 'tax_code' => $calculation->penalty_tax_code, 'debit_amount' => $calculation->calculated_penalty_amount, 'credit_amount' => '0.00'] + $common;

            if (! $calculation->interest_added_to_tax && $calculation->interest_tax_code !== null && Cents::from($calculation->calculated_interest_amount) > 0) {
                $lines[] = ['section' => (string) ($catalog[$calculation->interest_tax_code]['section'] ?? 'erario'), 'tax_code' => $calculation->interest_tax_code, 'debit_amount' => $calculation->calculated_interest_amount, 'credit_amount' => '0.00'] + $common;
            }

            return $this->f24->replaceLines($f24, $lines);
        });
    }

    /**
     * Interest grouped by calendar year, with the day by day segments of each year.
     *
     * @return list<array{year: int, days: int, amount: string, segments: list<array<string, mixed>>}>
     */
    private function breakdown(RavvedimentoResult $result): array
    {
        $years = [];

        foreach ($result->interestSegments as $segment) {
            /** @var InterestSegment $segment */
            $years[$segment->year] ??= ['year' => $segment->year, 'days' => 0, 'exact' => 0.0, 'segments' => []];
            $years[$segment->year]['days'] += $segment->days;
            $years[$segment->year]['exact'] += $segment->exactCents;
            $years[$segment->year]['segments'][] = $segment->toArray();
        }

        return array_values(array_map(static fn (array $year): array => [
            'year' => $year['year'],
            'days' => $year['days'],
            'amount' => Cents::format((int) round($year['exact'])),
            'segments' => $year['segments'],
        ], $years));
    }
}
