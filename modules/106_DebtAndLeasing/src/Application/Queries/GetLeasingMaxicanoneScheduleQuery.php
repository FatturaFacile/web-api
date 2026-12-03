<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Queries;

use Modules\DebtAndLeasing\Application\Services\LeasingScheduleService;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Services\FiscalYearCalendar;
use Modules\DebtAndLeasing\Domain\Services\LeaseFinancialMethodCalculator;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\DebtAndLeasing\Models\MaxicanonePosting;

/**
 * Multi-year risconto attivo of the maxicanone (exact contract days) with the yearly postings already booked.
 */
final readonly class GetLeasingMaxicanoneScheduleQuery
{
    public function __construct(private LeasingScheduleService $leases, private LeaseFinancialMethodCalculator $calculator) {}

    /**
     * @return array{applicable: bool, total_contract_days: int, maxicanone: string, rows: list<array<string, mixed>>}
     */
    public function __invoke(LeasingContractSchedule $lease): array
    {
        $terms = $this->leases->terms($lease);
        $applicable = $lease->accounting_method === LeasingAccountingMethod::FINANCIAL_COMMITMENT_OIC12;
        $posted = MaxicanonePosting::query()->where('leasing_contract_id', $lease->id)->get()->keyBy('fiscal_year');

        $rows = [];
        foreach ($this->calculator->maxicanoneDeferral($terms, new FiscalYearCalendar) as $row) {
            $record = $posted->get($row['fiscal_year']);
            $rows[] = $row + [
                'posted' => $record !== null,
                'movement_amount' => $record === null ? null : bcadd((string) $record->movement_amount, '0', 2),
                'journal_entry_id' => $record?->journal_entry_id,
            ];
        }

        return [
            'applicable' => $applicable,
            'total_contract_days' => $this->calculator->totalContractDays($terms->startDate, $terms->endDate),
            'maxicanone' => $terms->initialDownPayment,
            'rows' => $rows,
        ];
    }
}
