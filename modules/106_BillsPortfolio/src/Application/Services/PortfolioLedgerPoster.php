<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use Illuminate\Support\Str;
use Modules\BillsPortfolio\Domain\Data\PostingPlan;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Exceptions\FiscalPeriodException;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;

/**
 * Posts a {@see PostingPlan} through the double-entry posting service, or describes it for a preview (the accounts are not created by a preview).
 */
final readonly class PortfolioLedgerPoster
{
    public function __construct(
        private DoubleEntryPostingServiceInterface $postingService,
        private FiscalPeriodResolver $periods,
        private PortfolioAccounts $accounts,
    ) {}

    /**
     * @throws PortfolioException fiscal_period, unbalanced_entry
     */
    public function post(PostingPlan $plan, ?string $userId): JournalEntry
    {
        if (! $plan->isBalanced()) {
            throw PortfolioException::because('unbalanced_entry', ['debit' => $plan->totalDebit(), 'credit' => $plan->totalCredit()]);
        }

        try {
            $period = $this->periods->forDate($plan->tenantId, $plan->date);
        } catch (FiscalPeriodException $exception) {
            throw PortfolioException::because('fiscal_period', ['detail' => $exception->getMessage()]);
        }

        $lines = [];

        foreach ($plan->lines as $line) {
            $account = $this->accounts->resolve($plan->tenantId, $line['key'], $plan->bankAccountId);
            $lines[] = ['account_id' => $account->id, 'debit_amount' => $line['debit_amount'], 'credit_amount' => $line['credit_amount'], 'description' => $line['description']];
        }

        return $this->postingService->createAndPost([
            'tenant_id' => $plan->tenantId,
            'company_id' => $plan->companyId,
            'fiscal_period_id' => $period->id,
            'entry_number' => 'EFF-'.$plan->prefix.'-'.strtoupper(Str::random(8)),
            'posting_date' => $plan->date,
            'document_date' => $plan->date,
            'source_document_type' => $plan->sourceType,
            'source_document_id' => $plan->sourceId,
            'journal_type' => 'standard',
            'description' => $plan->description,
            'lines' => $lines,
        ], $userId);
    }

    /**
     * The entry as the accountant will see it: the account code and name of every line, the totals and whether it balances.
     *
     * @return array{description: string, date: string, lines: list<array<string, string>>, total_debit: string, total_credit: string, balanced: bool}
     */
    public function describe(PostingPlan $plan): array
    {
        $lines = [];

        foreach ($plan->lines as $line) {
            $account = $this->accounts->describe($plan->tenantId, $line['key'], $plan->bankAccountId);
            $lines[] = ['account_code' => $account['code'], 'account_name' => $account['name'], 'debit_amount' => $line['debit_amount'], 'credit_amount' => $line['credit_amount'], 'description' => $line['description']];
        }

        return [
            'description' => $plan->description,
            'date' => $plan->date,
            'lines' => $lines,
            'total_debit' => $plan->totalDebit(),
            'total_credit' => $plan->totalCredit(),
            'balanced' => $plan->isBalanced(),
        ];
    }
}
