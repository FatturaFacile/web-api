<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Services;

use App\Models\PassiveInvoice;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\IntellectualProperty\Domain\Data\RoyaltyPeriod;
use Modules\IntellectualProperty\Domain\Data\RoyaltyResult;
use Modules\IntellectualProperty\Domain\Data\RoyaltyTerms;
use Modules\IntellectualProperty\Domain\Enums\AgreementDirection;
use Modules\IntellectualProperty\Domain\Enums\AgreementStatus;
use Modules\IntellectualProperty\Domain\Enums\GuaranteePeriod;
use Modules\IntellectualProperty\Domain\Enums\StatementStatus;
use Modules\IntellectualProperty\Domain\Exceptions\IntellectualPropertyException;
use Modules\IntellectualProperty\Domain\Services\RoyaltyCalculator;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;
use Modules\IntellectualProperty\Models\IpRoyaltyStatement;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;

/**
 * Royalty statements of a licensing agreement: aggregation of the ERP sales of the covered SKUs and territories, deductions, tiered royalty, advance
 * recoupment, minimum guarantee shortfall and withholding (CalculateQuarterlyRoyaltyStatementAndShortfall). A confirmed statement decrements the advance
 * balance and generates the draft sales invoice (licensing out) or the passive self-invoice (licensing in).
 */
final class RoyaltyStatementService
{
    public function __construct(
        private readonly AgreementService $agreements,
        private readonly SalesAggregator $sales,
        private readonly RoyaltyCalculator $calculator,
        private readonly InvoicingServiceInterface $invoicing,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * Calculation without saving.
     *
     * @param  array<string, mixed>  $overrides  gross_sales_amount, returns, unconditional_discounts, freight, units_sold: figures reported by the counterparty
     * @return array{result: RoyaltyResult, source_data: array<string, mixed>, period: array{start: string, end: string, months: int}}
     *
     * @throws IntellectualPropertyException agreement_not_found | invalid_period | period_outside_agreement | period_overlaps_statement
     */
    public function preview(string $agreementId, string $periodStart, string $periodEnd, array $overrides = [], ?string $ignoreStatementId = null): array
    {
        $agreement = $this->agreements->find($agreementId);
        [$start, $end] = $this->period($agreement, $periodStart, $periodEnd, $ignoreStatementId);
        $source = $this->collect($agreement, $start, $end, $overrides);

        return ['result' => $this->compute($agreement, $source, $start, $end), 'source_data' => $source, 'period' => ['start' => $start->toDateString(), 'end' => $end->toDateString(), 'months' => $this->months($start, $end)]];
    }

    /**
     * Saves the calculation as the draft of the period (an existing draft of the same period is replaced).
     *
     * @param  array<string, mixed>  $overrides
     */
    public function generate(string $agreementId, string $periodStart, string $periodEnd, array $overrides, ?string $userId): IpRoyaltyStatement
    {
        return DB::transaction(function () use ($agreementId, $periodStart, $periodEnd, $overrides, $userId): IpRoyaltyStatement {
            $agreement = $this->agreements->find($agreementId);

            if (! in_array($agreement->status, [AgreementStatus::ACTIVE, AgreementStatus::SUSPENDED, AgreementStatus::EXPIRED], true)) {
                throw IntellectualPropertyException::because('agreement_not_active');
            }

            $draft = IpRoyaltyStatement::query()->where('agreement_id', $agreementId)->where('status', StatementStatus::DRAFT->value)
                ->whereDate('period_start', $periodStart)->whereDate('period_end', $periodEnd)->first();

            $calculation = $this->preview($agreementId, $periodStart, $periodEnd, $overrides, $draft !== null ? (string) $draft->id : null);
            $payload = $calculation['result']->toArray() + [
                'period_start' => $periodStart,
                'period_end' => $periodEnd,
                'currency' => $agreement->currency,
                'source_data' => $calculation['source_data'],
            ];

            if ($draft !== null) {
                $draft->update($payload);

                return $draft->refresh();
            }

            return IpRoyaltyStatement::query()->create($payload + [
                'agreement_id' => $agreementId,
                'statement_number' => $this->nextNumber($periodEnd),
                'status' => StatementStatus::DRAFT->value,
                'created_by' => $userId,
            ])->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $filters  agreement_id, status
     * @return LengthAwarePaginator<int, IpRoyaltyStatement>
     */
    public function list(array $filters, int $perPage): LengthAwarePaginator
    {
        return IpRoyaltyStatement::query()
            ->with('agreement:id,contract_code,direction')
            ->when($filters['agreement_id'] ?? null, static fn ($query, string $id) => $query->where('agreement_id', $id))
            ->when($filters['status'] ?? null, static fn ($query, string $status) => $query->where('status', $status))
            ->orderByDesc('period_end')
            ->paginate($perPage);
    }

    /**
     * @throws IntellectualPropertyException statement_not_found
     */
    public function find(string $id): IpRoyaltyStatement
    {
        return IpRoyaltyStatement::query()->find($id) ?? throw IntellectualPropertyException::because('statement_not_found', [], 404);
    }

    /**
     * Confirmation: the draft is calculated again on the current state of the agreement (earlier confirmations change the cumulative volume, the advance
     * balance and the guarantee), the advance balance is decremented and the invoice is generated.
     *
     * @throws IntellectualPropertyException statement_not_draft | period_overlaps_statement
     */
    public function confirm(string $id, ?string $userId): IpRoyaltyStatement
    {
        return DB::transaction(function () use ($id, $userId): IpRoyaltyStatement {
            $statement = $this->find($id);
            IpLicensingAgreement::query()->whereKey($statement->agreement_id)->lockForUpdate()->first();
            $agreement = $this->agreements->find((string) $statement->agreement_id);

            if ($statement->status !== StatementStatus::DRAFT) {
                throw IntellectualPropertyException::because('statement_not_draft');
            }

            [$start, $end] = $this->period($agreement, $statement->period_start->toDateString(), $statement->period_end->toDateString(), (string) $statement->id);
            $result = $this->compute($agreement, (array) $statement->source_data, $start, $end);
            $statement->fill($result->toArray());

            $recouped = min((float) $result->advanceRecouped, (float) $agreement->advance_recoupment_balance);
            $agreement->update(['advance_recoupment_balance' => round((float) $agreement->advance_recoupment_balance - $recouped, 2)]);

            $statement->status = StatementStatus::CONFIRMED;
            $statement->confirmed_at = now();
            $statement->save();

            $this->invoice($statement, $agreement, $result, $userId);

            return $statement->refresh();
        });
    }

    /**
     * @throws IntellectualPropertyException statement_invalid_transition
     */
    public function dispute(string $id): IpRoyaltyStatement
    {
        $statement = $this->find($id);

        if (! in_array($statement->status, [StatementStatus::CONFIRMED, StatementStatus::INVOICED], true)) {
            throw IntellectualPropertyException::because('statement_invalid_transition');
        }

        $statement->update(['status' => StatementStatus::DISPUTED->value]);

        return $statement->refresh();
    }

    /**
     * @throws IntellectualPropertyException statement_invalid_transition
     */
    public function settle(string $id): IpRoyaltyStatement
    {
        $statement = $this->find($id);

        if (! in_array($statement->status, [StatementStatus::CONFIRMED, StatementStatus::INVOICED, StatementStatus::DISPUTED], true)) {
            throw IntellectualPropertyException::because('statement_invalid_transition');
        }

        $statement->update(['status' => StatementStatus::SETTLED->value]);

        return $statement->refresh();
    }

    /**
     * @throws IntellectualPropertyException statement_not_draft
     */
    public function delete(string $id): void
    {
        $statement = $this->find($id);

        if ($statement->status !== StatementStatus::DRAFT) {
            throw IntellectualPropertyException::because('statement_not_draft');
        }

        $statement->delete();
    }

    /**
     * @return array{0: CarbonImmutable, 1: CarbonImmutable}
     */
    private function period(IpLicensingAgreement $agreement, string $periodStart, string $periodEnd, ?string $ignoreStatementId): array
    {
        $start = CarbonImmutable::parse($periodStart)->startOfDay();
        $end = CarbonImmutable::parse($periodEnd)->startOfDay();

        if ($end->lessThan($start)) {
            throw IntellectualPropertyException::because('invalid_period');
        }

        $effective = CarbonImmutable::parse($agreement->effective_date);

        if ($start->lessThan($effective) || ($agreement->expiration_date !== null && $end->greaterThan(CarbonImmutable::parse($agreement->expiration_date)))) {
            throw IntellectualPropertyException::because('period_outside_agreement');
        }

        $overlap = IpRoyaltyStatement::query()->where('agreement_id', $agreement->id)
            ->whereNotIn('status', [StatementStatus::DRAFT->value])
            ->when($ignoreStatementId, static fn ($query, string $id) => $query->whereKeyNot($id))
            ->whereDate('period_start', '<=', $end->toDateString())
            ->whereDate('period_end', '>=', $start->toDateString())
            ->exists();

        if ($overlap) {
            throw IntellectualPropertyException::because('period_overlaps_statement');
        }

        return [$start, $end];
    }

    /**
     * ERP sales of the covered SKUs and territories, with the figures reported by hand taking precedence.
     *
     * @param  array<string, mixed>  $overrides
     * @return array<string, mixed>
     */
    private function collect(IpLicensingAgreement $agreement, CarbonImmutable $start, CarbonImmutable $end, array $overrides): array
    {
        $aggregation = $this->sales->aggregate($agreement->covered_product_skus ?? [], $agreement->territory_codes ?? [], $agreement->currency, $start, $end);
        $reported = [];

        foreach (['gross_sales_amount' => 'gross', 'returns' => 'returns', 'unconditional_discounts' => 'discounts', 'freight' => 'freight', 'units_sold' => 'units'] as $input => $key) {
            if (isset($overrides[$input]) && $overrides[$input] !== '') {
                $reported[$key] = round((float) $overrides[$input], $key === 'units' ? 4 : 2);
            }
        }

        return [
            'erp' => $aggregation,
            'reported' => $reported,
            'used' => $reported + Arr::only($aggregation, ['gross', 'returns', 'discounts', 'freight', 'units']),
        ];
    }

    /**
     * @param  array<string, mixed>  $source
     */
    private function compute(IpLicensingAgreement $agreement, array $source, CarbonImmutable $start, CarbonImmutable $end): RoyaltyResult
    {
        $used = (array) ($source['used'] ?? []);
        [$base, $units, $earned] = $this->cumulative($agreement, $start);
        $annual = $agreement->minimum_guarantee_period === GuaranteePeriod::ANNUAL;
        $closesYear = $end->greaterThanOrEqualTo($start->endOfYear()->startOfDay())
            || ($agreement->expiration_date !== null && $end->greaterThanOrEqualTo(CarbonImmutable::parse($agreement->expiration_date)));

        $terms = new RoyaltyTerms(
            $agreement->royalty_basis,
            $agreement->tier_mode,
            (array) $agreement->royalty_rate_tiers,
            [
                'returns' => (bool) ($agreement->deductible_items_config['returns'] ?? false),
                'unconditional_discounts' => (bool) ($agreement->deductible_items_config['unconditional_discounts'] ?? false),
                'freight' => (bool) ($agreement->deductible_items_config['freight'] ?? false),
            ],
            (float) $agreement->minimum_guarantee_amount,
            $agreement->minimum_guarantee_period,
            (float) $agreement->advance_recoupment_balance,
            $agreement->withholding_tax_regime,
            (float) $agreement->withholding_tax_rate,
        );

        return $this->calculator->calculate($terms, new RoyaltyPeriod(
            (float) ($used['gross'] ?? 0),
            (float) ($used['returns'] ?? 0),
            (float) ($used['discounts'] ?? 0),
            (float) ($used['freight'] ?? 0),
            (float) ($used['units'] ?? 0),
            $this->months($start, $end),
            $base,
            $units,
            $earned,
            ! $annual || $closesYear,
        ));
    }

    /**
     * Net base, units and earned royalty of the confirmed statements of the same calendar year that end before the period.
     *
     * @return array{0: float, 1: float, 2: float}
     */
    private function cumulative(IpLicensingAgreement $agreement, CarbonImmutable $start): array
    {
        $rows = IpRoyaltyStatement::query()->where('agreement_id', $agreement->id)
            ->whereIn('status', [StatementStatus::CONFIRMED->value, StatementStatus::INVOICED->value, StatementStatus::SETTLED->value])
            ->whereDate('period_start', '>=', $start->startOfYear()->toDateString())
            ->whereDate('period_end', '<', $start->toDateString())
            ->get(['net_royalty_base_amount', 'units_sold', 'calculated_royalty_amount']);

        return [
            (float) $rows->sum('net_royalty_base_amount'),
            (float) $rows->sum('units_sold'),
            (float) $rows->sum('calculated_royalty_amount'),
        ];
    }

    private function months(CarbonImmutable $start, CarbonImmutable $end): int
    {
        return max(1, (int) round($start->diffInMonths($end->addDay())));
    }

    /**
     * Sales invoice (licensing out) or passive self-invoice (licensing in) of the amount payable gross; nothing is generated when the advance covers the
     * royalty entirely.
     */
    private function invoice(IpRoyaltyStatement $statement, IpLicensingAgreement $agreement, RoyaltyResult $result, ?string $userId): void
    {
        if ($result->totalGross <= 0.0) {
            return;
        }

        if ($agreement->direction === AgreementDirection::LICENSING_OUT) {
            $invoice = $this->invoicing->createInvoice($this->salesHeader($statement, $agreement, $userId), $this->salesLines($statement, $result, $this->tenantCountry()));
            $statement->update(['generated_invoice_id' => (string) $invoice->id, 'generated_invoice_type' => 'sales', 'status' => StatementStatus::INVOICED->value]);

            return;
        }

        $passive = PassiveInvoice::query()->create([
            'supplier_id' => (string) $agreement->counterparty_id,
            'invoice_number' => $statement->statement_number,
            'date' => now()->toDateString(),
            'due_date' => now()->addDays(30)->toDateString(),
            'document_type' => 'TD01',
            'total_amount' => $result->totalGross,
            'total_net' => $result->totalGross,
            'total_tax' => 0,
            'currency' => $agreement->currency,
            'payment_status' => 'unpaid',
            'total_paid' => 0,
            'withholding_tax_amount' => $result->withholdingAmount,
            'created_by' => $userId,
        ]);

        $statement->update(['generated_invoice_id' => (string) $passive->id, 'generated_invoice_type' => 'passive', 'status' => StatementStatus::INVOICED->value]);
    }

    /**
     * @return array<string, mixed>
     */
    private function salesHeader(IpRoyaltyStatement $statement, IpLicensingAgreement $agreement, ?string $userId): array
    {
        return [
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'contact_id' => (string) $agreement->counterparty_id,
            'invoice_type' => 'standard',
            'document_type' => 'TD01',
            'date' => now()->toDateString(),
            'currency' => $agreement->currency,
            'jurisdiction' => $this->tenantCountry() === 'CH' ? 'CH' : 'IT',
            'notes' => $statement->statement_number.' — '.$agreement->contract_code,
            'created_by' => $userId,
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function salesLines(IpRoyaltyStatement $statement, RoyaltyResult $result, string $country): array
    {
        $period = $statement->period_start->toDateString().' / '.$statement->period_end->toDateString();
        $natura = $country === 'CH' ? [] : ['natura' => 'N2.1'];
        $taxRate = (float) config('intellectual_property.invoice.tax_rate_out');
        $lines = [];

        if ($result->netAfterRecoupment > 0.0) {
            $description = __('intellectual_property.invoice.royalty_line', ['period' => $period]);

            if ($result->advanceRecouped > 0.0) {
                $description .= ' ('.__('intellectual_property.invoice.advance_line', ['amount' => number_format($result->advanceRecouped, 2, '.', '')]).')';
            }

            $lines[] = ['description' => $description, 'quantity' => 1, 'unit_price' => $result->netAfterRecoupment, 'tax_rate' => $taxRate] + $natura;
        }

        if ($result->guaranteeShortfall > 0.0) {
            $lines[] = ['description' => __('intellectual_property.invoice.shortfall_line', ['period' => $period]), 'quantity' => 1, 'unit_price' => $result->guaranteeShortfall, 'tax_rate' => $taxRate] + $natura;
        }

        return $lines;
    }

    private function tenantCountry(): string
    {
        return strtoupper((string) Tenant::query()->whereKey($this->tenantContext->getTenantId())->value('country'));
    }

    private function nextNumber(string $periodEnd): string
    {
        $year = CarbonImmutable::parse($periodEnd)->year;
        $next = IpRoyaltyStatement::withTrashed()->count() + 1;

        do {
            $number = sprintf('RS-%d-%05d', $year, $next++);
        } while (IpRoyaltyStatement::withTrashed()->where('statement_number', $number)->exists());

        return $number;
    }
}
