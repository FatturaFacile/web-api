<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Illuminate\Database\Query\Builder;
use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Posted general ledger lines of the window whose account code starts with one of the prefixes configured for the chart standard of the account
 * (criteria `accounts`: standard => prefixes, e.g. ch_kmu_pme => [30, 32], it_general_ledger => [40.01]). Amounts are in the functional currency.
 */
final class GeneralLedgerExtractor extends AbstractExtractor
{
    public function domain(): SourceDomain
    {
        return SourceDomain::ACCOUNTING_GL;
    }

    protected function kind(ExtractionSpec $spec): LineageKind
    {
        return LineageKind::GL_LINES;
    }

    protected function columns(ExtractionSpec $spec): array
    {
        return [
            $this->col('posting_date', 'date'), $this->col('voucher'), $this->col('account_code'), $this->col('account_name'), $this->col('description'),
            $this->col('debit', 'money'), $this->col('credit', 'money'), $this->col('amount', 'money'),
        ];
    }

    protected function query(ExtractionSpec $spec): ?Builder
    {
        if (! $this->hasTables(['journal_lines', 'journal_entries', 'chart_of_accounts'])) {
            return null;
        }

        $accounts = (array) $spec->criterion('accounts', []);
        $debit = 'COALESCE(l.functional_debit, l.debit_amount, 0)';
        $credit = 'COALESCE(l.functional_credit, l.credit_amount, 0)';
        $amount = match ($spec->aggregation) {
            AggregationMethod::SUM_DEBIT => $debit,
            AggregationMethod::SUM_CREDIT => $credit,
            default => "({$debit} - {$credit})",
        };

        return $this->table('journal_lines', 'l', $spec)
            ->join('journal_entries as e', 'e.id', '=', 'l.journal_entry_id')
            ->join('chart_of_accounts as a', 'a.id', '=', 'l.account_id')
            ->where('e.status', 'posted')
            ->whereNull('e.deleted_at')
            ->where('e.ledger_type', (string) $spec->criterion('ledger_type', 'statutory'))
            ->whereBetween('e.posting_date', [$spec->fromDate(), $spec->toDate()])
            ->where(function (Builder $outer) use ($accounts): void {
                $outer->whereRaw('1 = 0');

                foreach ($accounts as $standard => $prefixes) {
                    foreach ((array) $prefixes as $prefix) {
                        $outer->orWhere(fn (Builder $q) => $q->where('a.standard', (string) $standard)->where('a.code', 'like', $prefix.'%'));
                    }
                }
            })
            ->selectRaw("l.id as id, l.id as subject_key, e.posting_date as posting_date, COALESCE(e.document_number, e.entry_number) as voucher, a.code as account_code, a.name as account_name, l.description as description, {$debit} as debit, {$credit} as credit, {$amount} as amount");
    }
}
