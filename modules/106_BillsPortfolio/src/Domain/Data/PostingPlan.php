<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Data;

/**
 * An accounting entry before it is posted: the lines name their account by a key (`receivable`, `payable`, `bank` or `r:<role>` for the accounts of
 * the portfolio roles), so the same plan can be shown as a preview or posted to the ledger.
 */
final readonly class PostingPlan
{
    /**
     * @param  list<array{key: string, debit_amount: string, credit_amount: string, description: string}>  $lines
     */
    public function __construct(
        public string $tenantId,
        public string $companyId,
        public string $date,
        public string $prefix,
        public string $sourceType,
        public string $sourceId,
        public string $description,
        public ?string $bankAccountId,
        public array $lines,
    ) {}

    public function totalDebit(): string
    {
        return $this->sum('debit_amount');
    }

    public function totalCredit(): string
    {
        return $this->sum('credit_amount');
    }

    public function isBalanced(): bool
    {
        return bccomp($this->totalDebit(), $this->totalCredit(), 2) === 0;
    }

    private function sum(string $column): string
    {
        $total = '0.00';

        foreach ($this->lines as $line) {
            $total = bcadd($total, $line[$column], 2);
        }

        return $total;
    }
}
