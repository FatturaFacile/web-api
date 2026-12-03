<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Queries;

use DateTimeImmutable;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\DebtAndLeasing\Support\ContactLabel;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\Projects\Contracts\ProjectFxRateResolverInterface;
use Modules\Treasury\Models\BankAccount;

/**
 * Posizione Finanziaria Netta (PFN) = (short-term financial debt < 12 months + long-term financial debt > 12 months +
 * IFRS 16 / FER 13 lease liabilities) - (cash and bank balances + short-term liquid financial assets), by currency,
 * institution, rate type and maturity bucket. Leases under the OIC 12 patrimonial method are off balance sheet: they are
 * reported as commitments, not as debt.
 */
final readonly class GetNetFinancialPositionPfnQuery
{
    private const array BUCKETS = ['up_to_12_months', 'one_to_two_years', 'two_to_five_years', 'over_five_years'];

    public function __construct(
        private FinancialActuarialEngine $engine,
        private ProjectFxRateResolverInterface $fx,
    ) {}

    /**
     * @param  array<string, string>  $liquidFinancialAssets  currency => amount of short-term liquid financial assets (securities, term deposits)
     * @return array<string, mixed>
     */
    public function __invoke(string $tenantId, ?string $asOf = null, ?string $reportingCurrency = null, array $liquidFinancialAssets = []): array
    {
        $date = new DateTimeImmutable($asOf ?? now()->toDateString());
        $reporting = strtoupper($reportingCurrency ?? TenantAccountingCurrency::of($tenantId));

        /** @var list<array<string, mixed>> $debts */
        $debts = [];
        $commitments = [];
        $this->loanDebts($date, $debts);
        $this->leaseDebts($date, $debts, $commitments);

        $perCurrency = [];
        foreach ($debts as $debt) {
            $currency = (string) $debt['currency'];
            $perCurrency[$currency] ??= $this->emptyCurrency();
            if ($debt['kind'] === 'leasing') {
                $perCurrency[$currency]['lease_liabilities'] = bcadd($perCurrency[$currency]['lease_liabilities'], (string) $debt['residual'], 2);
            } else {
                $perCurrency[$currency]['short_term_debt'] = bcadd($perCurrency[$currency]['short_term_debt'], (string) $debt['short_term'], 2);
                $perCurrency[$currency]['long_term_debt'] = bcadd($perCurrency[$currency]['long_term_debt'], (string) $debt['long_term'], 2);
            }
        }

        $banks = BankAccount::query()->where('is_active', true)->get(['currency', 'current_balance']);
        foreach ($banks as $bank) {
            $currency = strtoupper((string) $bank->currency);
            $perCurrency[$currency] ??= $this->emptyCurrency();
            $perCurrency[$currency]['cash'] = bcadd($perCurrency[$currency]['cash'], $this->engine->round((string) $bank->current_balance), 2);
        }
        foreach ($liquidFinancialAssets as $currency => $amount) {
            $currency = strtoupper($currency);
            $perCurrency[$currency] ??= $this->emptyCurrency();
            $perCurrency[$currency]['liquid_financial_assets'] = bcadd($perCurrency[$currency]['liquid_financial_assets'], $this->engine->round($amount), 2);
        }

        $guarantees = [];
        foreach (BankGuaranteeSurety::query()->outstanding()->get(['currency', 'guaranteed_amount']) as $guarantee) {
            $currency = strtoupper($guarantee->currency);
            $guarantees[$currency] = bcadd($guarantees[$currency] ?? '0.00', $this->engine->round((string) $guarantee->guaranteed_amount), 2);
        }

        $rates = [];
        $unconverted = [];
        $currencies = array_unique([...array_keys($perCurrency), ...array_keys($guarantees), ...array_keys($commitments)]);
        foreach ($currencies as $currency) {
            $rate = $currency === $reporting ? '1.000000' : $this->fx->rateOn($tenantId, (string) $currency, $date->format('Y-m-d'));
            if ($rate === null) {
                $unconverted[] = (string) $currency;

                continue;
            }
            $rates[(string) $currency] = $rate;
        }

        $byCurrency = [];
        $totals = $this->emptyCurrency();
        foreach ($perCurrency as $currency => $figures) {
            $figures['pfn'] = bcsub(bcadd(bcadd($figures['short_term_debt'], $figures['long_term_debt'], 2), $figures['lease_liabilities'], 2), bcadd($figures['cash'], $figures['liquid_financial_assets'], 2), 2);
            $byCurrency[] = ['currency' => (string) $currency, 'rate_to_reporting' => $rates[$currency] ?? null] + $figures;
            if (isset($rates[$currency])) {
                foreach (['short_term_debt', 'long_term_debt', 'lease_liabilities', 'cash', 'liquid_financial_assets'] as $field) {
                    $totals[$field] = bcadd($totals[$field], $this->convert($figures[$field], $rates[$currency]), 2);
                }
            }
        }
        $gross = bcadd(bcadd($totals['short_term_debt'], $totals['long_term_debt'], 2), $totals['lease_liabilities'], 2);

        // Breakdowns and cost of debt, in the reporting currency.
        $byInstitution = [];
        $byRateType = ['fixed' => '0.00', 'variable' => '0.00'];
        $composition = ['loans' => '0.00', 'mortgages' => '0.00', 'leasing' => '0.00'];
        $ladder = array_fill_keys(self::BUCKETS, '0.00');
        $weighted = '0';
        foreach ($debts as $debt) {
            $rate = $rates[(string) $debt['currency']] ?? null;
            if ($rate === null) {
                continue;
            }
            $residual = $this->convert((string) $debt['residual'], $rate);
            $institution = (string) $debt['institution_id'];
            $byInstitution[$institution] ??= ['institution_id' => $institution, 'institution' => $debt['institution'], 'amount' => '0.00'];
            $byInstitution[$institution]['amount'] = bcadd($byInstitution[$institution]['amount'], $residual, 2);
            $byRateType[(string) $debt['rate_type']] = bcadd($byRateType[(string) $debt['rate_type']], $residual, 2);
            $composition[(string) $debt['composition']] = bcadd($composition[(string) $debt['composition']], $residual, 2);
            foreach ($debt['buckets'] as $bucket => $amount) {
                $ladder[$bucket] = bcadd($ladder[$bucket], $this->convert((string) $amount, $rate), 2);
            }
            $weighted = bcadd($weighted, bcmul($residual, (string) $debt['rate_percent'], 8), 8);
        }

        $guaranteeTotal = '0.00';
        foreach ($guarantees as $currency => $amount) {
            if (isset($rates[$currency])) {
                $guaranteeTotal = bcadd($guaranteeTotal, $this->convert($amount, $rates[$currency]), 2);
            }
        }
        $commitmentTotal = '0.00';
        foreach ($commitments as $currency => $amount) {
            if (isset($rates[$currency])) {
                $commitmentTotal = bcadd($commitmentTotal, $this->convert($amount, $rates[$currency]), 2);
            }
        }

        $hasDebt = bccomp($gross, '0', 2) > 0;

        return [
            'as_of' => $date->format('Y-m-d'),
            'reporting_currency' => $reporting,
            'totals' => [
                'short_term_debt' => $totals['short_term_debt'],
                'long_term_debt' => $totals['long_term_debt'],
                'lease_liabilities' => $totals['lease_liabilities'],
                'gross_debt' => $gross,
                'cash_and_equivalents' => bcadd($totals['cash'], $totals['liquid_financial_assets'], 2),
                'cash' => $totals['cash'],
                'liquid_financial_assets' => $totals['liquid_financial_assets'],
                'net_financial_position' => bcsub($gross, bcadd($totals['cash'], $totals['liquid_financial_assets'], 2), 2),
                'weighted_average_cost_of_debt_percent' => $hasDebt ? $this->engine->round(bcdiv($weighted, $gross, 8), 4) : '0.0000',
                'fixed_share_percent' => $hasDebt ? $this->engine->round(bcmul(bcdiv($byRateType['fixed'], $gross, 8), '100', 8)) : '0.00',
                'floating_share_percent' => $hasDebt ? $this->engine->round(bcmul(bcdiv($byRateType['variable'], $gross, 8), '100', 8)) : '0.00',
                'off_balance_sheet_guarantees' => $guaranteeTotal,
                'off_balance_sheet_lease_commitments' => $commitmentTotal,
            ],
            'by_currency' => $byCurrency,
            'by_institution' => array_values($byInstitution),
            'by_rate_type' => $byRateType,
            'composition' => $composition,
            'maturity_ladder' => array_map(static fn (string $bucket): array => ['bucket' => $bucket, 'amount' => $ladder[$bucket]], self::BUCKETS),
            'unconverted_currencies' => array_values(array_unique($unconverted)),
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $debts
     */
    private function loanDebts(DateTimeImmutable $date, array &$debts): void
    {
        $loans = FinancialLoanOrMortgage::query()->outstanding()->with('bank:id,company_name,first_name,last_name')->get();
        foreach ($loans as $loan) {
            $rows = $this->rows('loan', (string) $loan->id);
            $debts[] = $this->debt(
                kind: 'loan',
                composition: in_array($loan->loan_type->value, ['mortgage_it', 'swiss_fixed_rate_mortgage', 'swiss_saron_mortgage'], true) ? 'mortgages' : 'loans',
                id: (string) $loan->id,
                reference: $loan->code,
                institutionId: (string) $loan->bank_partner_id,
                institution: ContactLabel::of($loan->bank),
                currency: strtoupper($loan->currency),
                rateType: $loan->interest_type->isFloating() ? 'variable' : 'fixed',
                fallbackResidual: (string) $loan->residual_principal,
                fallbackMaturity: $loan->maturity_date->toDateString(),
                fallbackRate: (string) $loan->base_rate_percent,
                rows: $rows,
                date: $date,
            );
        }
    }

    /**
     * @param  list<array<string, mixed>>  $debts
     * @param  array<string, string>  $commitments
     */
    private function leaseDebts(DateTimeImmutable $date, array &$debts, array &$commitments): void
    {
        $leases = LeasingContractSchedule::query()->outstanding()->with('lessor:id,company_name,first_name,last_name')->get();
        foreach ($leases as $lease) {
            $rows = $this->rows('leasing', (string) $lease->id);
            if ($lease->accounting_method === LeasingAccountingMethod::FINANCIAL_COMMITMENT_OIC12) {
                $currency = strtoupper($lease->currency);
                $future = '0.00';
                foreach ($rows as $row) {
                    if ($row['due_date'] > $date->format('Y-m-d')) {
                        $future = bcadd($future, $this->engine->round((string) $row['total_installment_amount']), 2);
                    }
                }
                $commitments[$currency] = bcadd($commitments[$currency] ?? '0.00', $future, 2);

                continue;
            }
            $debts[] = $this->debt(
                kind: 'leasing',
                composition: 'leasing',
                id: (string) $lease->id,
                reference: $lease->contract_number,
                institutionId: (string) $lease->lessor_company_id,
                institution: ContactLabel::of($lease->lessor),
                currency: strtoupper($lease->currency),
                rateType: 'fixed',
                fallbackResidual: '0.00',
                fallbackMaturity: $lease->end_date->toDateString(),
                fallbackRate: (string) ($lease->implicit_interest_rate_tir ?? '0'),
                rows: $rows,
                date: $date,
            );
        }
    }

    /**
     * @param  list<array<string, string>>  $rows
     * @return array<string, mixed>
     */
    private function debt(string $kind, string $composition, string $id, string $reference, string $institutionId, ?string $institution, string $currency, string $rateType, string $fallbackResidual, string $fallbackMaturity, string $fallbackRate, array $rows, DateTimeImmutable $date): array
    {
        $today = $date->format('Y-m-d');
        $limit = $date->modify('+12 months')->format('Y-m-d');
        $buckets = array_fill_keys(self::BUCKETS, '0.00');
        $residual = null;
        $rate = $fallbackRate;
        $rateTaken = false;
        $short = '0.00';

        foreach ($rows as $row) {
            if ($row['due_date'] <= $today) {
                $residual = $this->engine->round($row['closing_principal']);

                continue;
            }
            $residual ??= $this->engine->round($row['opening_principal']);
            if (! $rateTaken) {
                // The rate in force is the one of the first installment still ahead.
                $rate = $row['applied_annual_rate_percent'];
                $rateTaken = true;
            }
            $principal = $this->engine->round($row['principal_share']);
            $buckets[$this->bucket($date, $row['due_date'])] = bcadd($buckets[$this->bucket($date, $row['due_date'])], $principal, 2);
            if ($row['due_date'] <= $limit) {
                $short = bcadd($short, $principal, 2);
            }
        }

        if ($rows === []) {
            $residual = $this->engine->round($fallbackResidual);
            $buckets[$this->bucket($date, $fallbackMaturity)] = $residual;
            $short = $fallbackMaturity <= $limit ? $residual : '0.00';
        }
        // Indirect amortization or rounding can leave a gap between the residual and the scheduled principal: it falls due at maturity.
        $scheduled = array_reduce($buckets, static fn (string $carry, string $amount): string => bcadd($carry, $amount, 2), '0.00');
        $gap = bcsub($residual, $scheduled, 2);
        if (bccomp($gap, '0', 2) !== 0 && $rows !== []) {
            $lastDue = (string) $rows[array_key_last($rows)]['due_date'];
            $buckets[$this->bucket($date, $lastDue)] = bcadd($buckets[$this->bucket($date, $lastDue)], $gap, 2);
            if ($lastDue <= $limit) {
                $short = bcadd($short, $gap, 2);
            }
        }

        return [
            'kind' => $kind,
            'composition' => $composition,
            'id' => $id,
            'reference' => $reference,
            'institution_id' => $institutionId,
            'institution' => $institution,
            'currency' => $currency,
            'rate_type' => $rateType,
            'rate_percent' => $rate,
            'residual' => $residual,
            'short_term' => $short,
            'long_term' => bcsub($residual, $short, 2),
            'buckets' => $buckets,
        ];
    }

    private function bucket(DateTimeImmutable $from, string $due): string
    {
        $dueDate = new DateTimeImmutable($due);

        return match (true) {
            $dueDate <= $from->modify('+12 months') => 'up_to_12_months',
            $dueDate <= $from->modify('+24 months') => 'one_to_two_years',
            $dueDate <= $from->modify('+60 months') => 'two_to_five_years',
            default => 'over_five_years',
        };
    }

    /**
     * @return list<array<string, string>>
     */
    private function rows(string $ownerType, string $ownerId): array
    {
        return AmortizationInstallment::query()
            ->where('owner_type', $ownerType)
            ->where('owner_id', $ownerId)
            ->orderBy('installment_number')
            ->get()
            ->map(static fn (AmortizationInstallment $row): array => [
                'due_date' => $row->due_date->toDateString(),
                'opening_principal' => (string) $row->opening_principal,
                'principal_share' => (string) $row->principal_share,
                'closing_principal' => (string) $row->closing_principal,
                'total_installment_amount' => (string) $row->total_installment_amount,
                'applied_annual_rate_percent' => (string) $row->applied_annual_rate_percent,
            ])
            ->all();
    }

    /**
     * @return array{short_term_debt: string, long_term_debt: string, lease_liabilities: string, cash: string, liquid_financial_assets: string}
     */
    private function emptyCurrency(): array
    {
        return ['short_term_debt' => '0.00', 'long_term_debt' => '0.00', 'lease_liabilities' => '0.00', 'cash' => '0.00', 'liquid_financial_assets' => '0.00'];
    }

    private function convert(string $amount, string $rate): string
    {
        return $this->engine->round(bcmul($amount, $rate, 8));
    }
}
