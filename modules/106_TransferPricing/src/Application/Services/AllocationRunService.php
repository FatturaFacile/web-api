<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\TransferPricing\Domain\Enums\AgreementStatus;
use Modules\TransferPricing\Domain\Enums\CostClassification;
use Modules\TransferPricing\Domain\Enums\RunStatus;
use Modules\TransferPricing\Domain\Enums\RunType;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Domain\Services\Cents;
use Modules\TransferPricing\Models\AllocationRun;
use Modules\TransferPricing\Models\AllocationRunLine;
use Modules\TransferPricing\Models\CountryFileDossier;
use Modules\TransferPricing\Models\IntercompanyAgreement;
use Modules\TransferPricing\Models\RunInvoice;

/**
 * Life cycle of an allocation run: preview (nothing stored), simulation (stored with its audit lines), manual reclassification of a cost with an audit
 * note, recalculation, approval (mirrored active / passive invoices and the locked evidentiary dossier) and reversal. The year-end transfer pricing
 * adjustment is a run of its own (YEAR_END_ADJUSTMENT) with one line.
 */
final class AllocationRunService
{
    public function __construct(
        private readonly CostCollector $collector,
        private readonly CostPlusAllocationEngine $engine,
        private readonly AgreementService $agreements,
        private readonly MirroredIntercompanyInvoiceService $invoices,
        private readonly CountryFileDossierGenerator $dossiers,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, AllocationRun>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return AllocationRun::query()
            ->when(! empty($filters['status']), fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['fiscal_year']), fn ($query) => $query->where('fiscal_year', (int) $filters['fiscal_year']))
            ->when(! empty($filters['run_type']), fn ($query) => $query->where('run_type', (string) $filters['run_type']))
            ->orderByDesc('period_end')
            ->orderByDesc('run_code')
            ->paginate($perPage);
    }

    public function find(string $id): AllocationRun
    {
        return AllocationRun::query()->find($id) ?? throw TransferPricingException::because('run_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, AllocationRunLine>
     */
    public function lines(string $runId, array $filters, int $perPage): LengthAwarePaginator
    {
        $this->find($runId);

        return AllocationRunLine::query()
            ->where('run_id', $runId)
            ->when(! empty($filters['agreement_id']), fn ($query) => $query->where('agreement_id', (string) $filters['agreement_id']))
            ->when(! empty($filters['cost_classification']), fn ($query) => $query->where('cost_classification', (string) $filters['cost_classification']))
            ->when(! empty($filters['q']), fn ($query) => $query->whereRaw('LOWER(source_description) LIKE ?', ['%'.mb_strtolower((string) $filters['q']).'%']))
            ->orderBy('posting_date')
            ->orderBy('id')
            ->paginate($perPage);
    }

    /**
     * Computes the run without storing anything: the cost base waterfall, the distribution per recipient and the mirrored invoices.
     *
     * @param  array<string, mixed>  $input
     * @return array<string, mixed>
     */
    public function preview(array $input): array
    {
        $context = $this->resolve($input);
        $allocation = $this->compute($context);

        return $this->previewPayload($context, $allocation);
    }

    /**
     * @param  array<string, mixed>  $input
     */
    public function create(array $input, ?string $userId): AllocationRun
    {
        $context = $this->resolve($input);
        $allocation = $this->compute($context);

        $run = DB::transaction(function () use ($context, $allocation, $userId): AllocationRun {
            $run = AllocationRun::query()->create([
                'group_id' => $context['agreements'][0]->group_id,
                'provider_company_id' => $context['agreements'][0]->provider_company_id,
                'provider_tenant_id' => (string) $this->tenants->getTenantId(),
                'run_code' => $this->nextCode($context['to']->year),
                'period_start' => $context['from']->toDateString(),
                'period_end' => $context['to']->toDateString(),
                'fiscal_year' => $context['to']->year,
                'period_kind' => $context['period_kind'],
                'run_type' => RunType::REGULAR->value,
                'status' => RunStatus::SIMULATED->value,
                'agreement_ids' => array_map(static fn (IntercompanyAgreement $agreement): string => (string) $agreement->getKey(), $context['agreements']),
                'currency' => $context['currency'],
                'exchange_rate' => $context['rate'],
                'notes' => $context['notes'],
                'created_by' => $userId,
            ] + $allocation['totals']);

            $this->storeLines($run, $allocation['lines']);

            return $run;
        });

        return $run;
    }

    /**
     * Run with its figures read from the stored lines.
     *
     * @return array<string, mixed>
     */
    public function detail(AllocationRun $run): array
    {
        $run->refresh();
        $lines = AllocationRunLine::query()->where('run_id', $run->getKey())->get();
        $agreements = IntercompanyAgreement::query()->whereIn('id', $run->agreement_ids)->get()->keyBy(fn (IntercompanyAgreement $agreement): string => (string) $agreement->getKey());
        $names = $this->agreements->entityNames($agreements);

        return [
            'by_agreement' => $this->byAgreement($lines, $agreements, $names),
            'waterfall' => $this->waterfall($run->only(['total_raw_costs', 'excluded_shareholder_costs', 'passthrough_costs', 'eligible_cost_base', 'applied_markup_amount', 'total_recharge_amount'])),
            'cost_sources' => $this->costSources($lines),
        ];
    }

    /**
     * @return Collection<int, RunInvoice>
     */
    public function invoices(AllocationRun $run): Collection
    {
        return RunInvoice::query()->where('run_id', $run->getKey())->orderBy('created_at')->get();
    }

    public function dossierOf(AllocationRun $run): ?CountryFileDossier
    {
        return CountryFileDossier::query()->where('run_id', $run->getKey())->first();
    }

    /**
     * Changes the treatment of one cost (every line of the source) with an audit note, and recalculates the run.
     */
    public function reclassify(string $runId, string $sourceId, string $classification, string $note, ?string $userId): AllocationRun
    {
        $run = $this->editable($runId);
        $target = CostClassification::tryFrom($classification) ?? throw TransferPricingException::because('invalid_classification');

        if (trim($note) === '') {
            throw TransferPricingException::because('override_note_required');
        }

        $lines = AllocationRunLine::query()->where('run_id', $runId)->where('source_reference_id', $sourceId)->get();

        if ($lines->isEmpty()) {
            throw TransferPricingException::because('source_not_in_run');
        }

        DB::transaction(function () use ($lines, $target, $note, $userId): void {
            foreach ($lines as $line) {
                $line->fill([
                    'original_classification' => $line->original_classification ?? $line->cost_classification,
                    'cost_classification' => $target->value,
                    'override_note' => trim($note),
                    'updated_by' => $userId,
                ])->save();
            }
        });

        return $this->recalculate($run->getKey(), $userId);
    }

    /**
     * Rebuilds the lines of a simulated run from the ledger, keeping the manual overrides.
     */
    public function recalculate(string $runId, ?string $userId): AllocationRun
    {
        $run = $this->editable($runId);
        $overrides = [];

        foreach (AllocationRunLine::query()->where('run_id', $runId)->whereNotNull('override_note')->get() as $line) {
            $overrides[(string) $line->source_reference_id] = ['classification' => $line->cost_classification->value, 'note' => (string) $line->override_note];
        }

        $context = $this->resolve([
            'period_start' => $run->period_start->toDateString(),
            'period_end' => $run->period_end->toDateString(),
            'period_kind' => $run->period_kind,
            'agreement_ids' => $run->agreement_ids,
            'exchange_rate' => (float) $run->exchange_rate,
            'currency' => $run->currency,
            'overrides' => [],
        ]);
        $context['overrides'] = $overrides;
        $allocation = $this->compute($context, (string) $run->getKey());

        DB::transaction(function () use ($run, $allocation, $userId): void {
            AllocationRunLine::query()->where('run_id', $run->getKey())->forceDelete();
            $run->fill($allocation['totals'] + ['updated_by' => $userId])->save();
            $this->storeLines($run, $allocation['lines']);
        });

        return $run;
    }

    /**
     * Approves the run: the mirrored invoices (active in the provider, passive in each recipient) and the evidentiary dossier, locked, in one transaction.
     */
    public function approve(string $runId, string $userId): AllocationRun
    {
        $run = DB::transaction(function () use ($runId, $userId): AllocationRun {
            $run = AllocationRun::query()->whereKey($runId)->lockForUpdate()->first() ?? throw TransferPricingException::because('run_not_found', [], 404);

            if ($run->status !== RunStatus::SIMULATED) {
                throw TransferPricingException::because('run_not_simulated');
            }

            if (Cents::from($run->total_recharge_amount) === 0) {
                throw TransferPricingException::because('run_empty');
            }

            foreach (IntercompanyAgreement::query()->whereIn('id', $run->agreement_ids)->get() as $agreement) {
                if (! $agreement->benefit_test_verified) {
                    throw TransferPricingException::because('benefit_test_not_verified', ['contract' => $agreement->contract_code]);
                }
            }

            $run->fill(['status' => RunStatus::APPROVED->value, 'approved_by' => $userId, 'approved_at' => now(), 'updated_by' => $userId])->save();

            $dossier = $this->dossiers->forRun($run);
            $this->invoices->issueForRun($run, $userId, $dossier);
            $this->dossiers->lock($dossier, $userId);

            $run->fill(['status' => RunStatus::INVOICED->value])->save();

            return $run;
        });

        return $run;
    }

    /**
     * Reverses a run: an invoiced run is credited (credit notes on the active invoices, mirrored to the recipients); a run that was never invoiced is discarded.
     */
    public function reverse(string $runId, string $reason, string $userId): AllocationRun
    {
        if (trim($reason) === '') {
            throw TransferPricingException::because('reason_required');
        }

        $run = DB::transaction(function () use ($runId, $reason, $userId): AllocationRun {
            $run = AllocationRun::query()->whereKey($runId)->lockForUpdate()->first() ?? throw TransferPricingException::because('run_not_found', [], 404);

            if ($run->status === RunStatus::REVERSED) {
                throw TransferPricingException::because('run_not_editable');
            }

            if ($run->status === RunStatus::INVOICED) {
                $this->invoices->creditRun($run, trim($reason), $userId);
            }

            $run->fill(['status' => RunStatus::REVERSED->value, 'reversal_reason' => trim($reason), 'updated_by' => $userId])->save();

            return $run;
        });

        return $run;
    }

    /**
     * Stores the year-end transfer pricing adjustment of an agreement as a run: a positive amount is a true-up, a negative one a true-down (credit).
     *
     * @param  array<string, mixed>  $adjustment  result of OecdBenchmarkCorridorService::adjustment()
     */
    public function createYearEnd(IntercompanyAgreement $agreement, int $fiscalYear, array $adjustment, ?string $notes, ?string $userId): AllocationRun
    {
        $amount = Cents::from($adjustment['adjustment']['adjustment_amount'] ?? '0');

        if ($amount === 0) {
            throw TransferPricingException::because('no_adjustment_needed');
        }

        $exists = AllocationRun::query()->where('run_type', RunType::YEAR_END_ADJUSTMENT->value)->where('fiscal_year', $fiscalYear)
            ->where('status', '!=', RunStatus::REVERSED->value)->get()
            ->contains(static fn (AllocationRun $run): bool => in_array((string) $agreement->getKey(), $run->agreement_ids, true));

        if ($exists) {
            throw TransferPricingException::because('adjustment_exists');
        }

        $run = DB::transaction(function () use ($agreement, $fiscalYear, $adjustment, $amount, $notes, $userId): AllocationRun {
            $formatted = Cents::format($amount);
            $run = AllocationRun::query()->create([
                'group_id' => $agreement->group_id,
                'provider_company_id' => $agreement->provider_company_id,
                'provider_tenant_id' => (string) $this->tenants->getTenantId(),
                'run_code' => $this->nextCode($fiscalYear),
                'period_start' => $fiscalYear.'-01-01',
                'period_end' => $fiscalYear.'-12-31',
                'fiscal_year' => $fiscalYear,
                'period_kind' => 'YEAR_END',
                'run_type' => RunType::YEAR_END_ADJUSTMENT->value,
                'status' => RunStatus::SIMULATED->value,
                'agreement_ids' => [(string) $agreement->getKey()],
                'total_raw_costs' => '0.00',
                'excluded_shareholder_costs' => '0.00',
                'passthrough_costs' => '0.00',
                'eligible_cost_base' => '0.00',
                'applied_markup_amount' => $formatted,
                'total_recharge_amount' => $formatted,
                'currency' => $agreement->currency,
                'exchange_rate' => 1,
                'notes' => $notes,
                'created_by' => $userId,
            ]);

            $this->storeLines($run, [[
                'agreement_id' => (string) $agreement->getKey(),
                'recipient_tenant_id' => (string) $agreement->recipient_tenant_id,
                'recipient_company_id' => $agreement->recipient_company_id,
                'cost_classification' => CostClassification::ELIGIBLE_INDIRECT->value,
                'original_classification' => null,
                'override_note' => null,
                'raw_amount' => '0.00',
                'driver_share_pct' => '100.000000',
                'allocated_base_amount' => '0.00',
                'markup_pct' => '0.0000',
                'markup_amount' => $formatted,
                'total_line_amount' => $formatted,
                'source_reference_type' => 'year_end_adjustment',
                'source_reference_id' => $agreement->getKey().':'.$fiscalYear.':'.$adjustment['indicator'],
                'source_description' => $adjustment['indicator'].' → '.number_format((float) ($adjustment['adjustment']['target'] ?? 0), 4, '.', ''),
                'account_code' => null,
                'cost_center_id' => null,
                'posting_date' => $fiscalYear.'-12-31',
                'benefit_test_evidence' => ['indicator' => $adjustment['indicator'], 'adjustment' => $adjustment['adjustment'], 'ytd' => $adjustment['ytd'] ?? null],
            ]]);

            return $run;
        });

        return $run;
    }

    /**
     * @param  array<string, mixed>  $input
     * @return array{agreements: list<IntercompanyAgreement>, from: CarbonImmutable, to: CarbonImmutable, rate: float, currency: string, period_kind: string, overrides: array<string, array{classification: string, note: string}>, notes: string|null}
     */
    private function resolve(array $input): array
    {
        $ids = array_values(array_unique(array_map('strval', (array) ($input['agreement_ids'] ?? []))));

        if ($ids === []) {
            throw TransferPricingException::because('agreements_required');
        }

        /** @var Collection<int, IntercompanyAgreement> $found */
        $found = IntercompanyAgreement::query()->whereIn('id', $ids)->orderBy('contract_code')->get();

        if ($found->count() !== count($ids)) {
            throw TransferPricingException::because('agreement_not_found', [], 404);
        }

        $from = CarbonImmutable::parse((string) $input['period_start'])->startOfDay();
        $to = CarbonImmutable::parse((string) $input['period_end'])->startOfDay();
        $currency = (string) ($input['currency'] ?? $found->first()->currency);

        foreach ($found as $agreement) {
            if ($agreement->status !== AgreementStatus::ACTIVE) {
                throw TransferPricingException::because('agreement_not_active', ['contract' => $agreement->contract_code]);
            }

            if (! $agreement->coversPeriod($from, $to)) {
                throw TransferPricingException::because('agreement_period_not_covered', ['contract' => $agreement->contract_code]);
            }

            if ($agreement->currency !== $currency) {
                throw TransferPricingException::because('currency_mismatch', ['contract' => $agreement->contract_code]);
            }
        }

        $overrides = [];

        foreach ((array) ($input['overrides'] ?? []) as $override) {
            if (CostClassification::tryFrom((string) ($override['classification'] ?? '')) === null) {
                throw TransferPricingException::because('invalid_classification');
            }

            if (trim((string) ($override['note'] ?? '')) === '') {
                throw TransferPricingException::because('override_note_required');
            }

            $overrides[(string) $override['source_reference_id']] = ['classification' => (string) $override['classification'], 'note' => trim((string) $override['note'])];
        }

        return [
            'agreements' => $found->values()->all(),
            'from' => $from,
            'to' => $to,
            'rate' => (float) ($input['exchange_rate'] ?? 1),
            'currency' => $currency,
            'period_kind' => (string) ($input['period_kind'] ?? 'MONTHLY'),
            'overrides' => $overrides,
            'notes' => isset($input['notes']) ? (string) $input['notes'] : null,
        ];
    }

    /**
     * @param  array{agreements: list<IntercompanyAgreement>, from: CarbonImmutable, to: CarbonImmutable, rate: float, overrides: array<string, array{classification: string, note: string}>}  $context
     * @return array{lines: list<array<string, mixed>>, totals: array<string, string>, by_agreement: array<string, array<string, string>>, drivers: array<string, float>}
     */
    private function compute(array $context, ?string $exceptRunId = null): array
    {
        $costs = $this->collector->collect($context['agreements'], $context['from'], $context['to'], $exceptRunId);

        return $this->engine->allocate($costs, $context['agreements'], $context['rate'], $context['overrides']);
    }

    /**
     * @param  array<string, mixed>  $context
     * @param  array{lines: list<array<string, mixed>>, totals: array<string, string>, by_agreement: array<string, array<string, string>>, drivers: array<string, float>}  $allocation
     * @return array<string, mixed>
     */
    private function previewPayload(array $context, array $allocation): array
    {
        /** @var list<IntercompanyAgreement> $agreements */
        $agreements = $context['agreements'];
        $names = $this->agreements->entityNames($agreements);
        $driverSum = array_sum($allocation['drivers']);
        $byAgreement = [];
        $invoices = [];

        foreach ($agreements as $agreement) {
            $id = (string) $agreement->getKey();
            $figures = $allocation['by_agreement'][$id];
            $recipient = $names[(string) $agreement->recipient_tenant_id] ?? null;
            $byAgreement[] = [
                'agreement_id' => $id,
                'contract_code' => $agreement->contract_code,
                'title' => $agreement->title,
                'recipient_tenant_id' => (string) $agreement->recipient_tenant_id,
                'recipient_name' => $recipient,
                'share_pct' => $driverSum > 0 ? round($allocation['drivers'][$id] / $driverSum * 100, 6) : 0.0,
                'markup_pct' => (float) $agreement->markup_percentage,
                'excluded' => $figures['excluded'],
                'passthrough' => $figures['passthrough'],
                'eligible' => $figures['eligible'],
                'markup' => $figures['markup'],
                'recharge' => $figures['recharge'],
            ];
            $invoices[] = [
                'agreement_id' => $id,
                'recipient_name' => $recipient,
                'net_amount' => $figures['recharge'],
                'currency' => $context['currency'],
                'items' => $this->invoices->itemsPreview($agreement, $figures),
            ];
        }

        $sources = [];

        foreach ($allocation['lines'] as $line) {
            $sources[$line['source_reference_id']] ??= [
                'source_reference_id' => $line['source_reference_id'],
                'source_description' => $line['source_description'],
                'posting_date' => $line['posting_date'],
                'account_code' => $line['account_code'],
                'cost_center_id' => $line['cost_center_id'],
                'classification' => $line['cost_classification'],
                'original_classification' => $line['original_classification'],
                'override_note' => $line['override_note'],
                'raw_amount' => $line['raw_amount'],
            ];
        }

        return [
            'header' => [
                'period_start' => $context['from']->toDateString(),
                'period_end' => $context['to']->toDateString(),
                'period_kind' => $context['period_kind'],
                'currency' => $context['currency'],
                'exchange_rate' => $context['rate'],
            ] + $allocation['totals'],
            'waterfall' => $this->waterfall($allocation['totals']),
            'by_agreement' => $byAgreement,
            'invoices_preview' => $invoices,
            'cost_sources' => array_values($sources),
        ];
    }

    /**
     * @param  array<string, mixed>  $totals
     * @return list<array{key: string, amount: string}>
     */
    private function waterfall(array $totals): array
    {
        return array_map(static fn (string $key): array => ['key' => $key, 'amount' => (string) $totals[$key]], [
            'total_raw_costs', 'excluded_shareholder_costs', 'passthrough_costs', 'eligible_cost_base', 'applied_markup_amount', 'total_recharge_amount',
        ]);
    }

    /**
     * @param  \Illuminate\Support\Collection<int, AllocationRunLine>  $lines
     * @param  \Illuminate\Support\Collection<string, IntercompanyAgreement>  $agreements
     * @param  array<string, string>  $names
     * @return list<array<string, mixed>>
     */
    private function byAgreement($lines, $agreements, array $names): array
    {
        $rows = [];

        foreach ($agreements as $id => $agreement) {
            $own = $lines->where('agreement_id', $id);
            $sum = static fn (callable $filter, string $field): int => $own->filter($filter)->sum(static fn (AllocationRunLine $line): int => Cents::from($line->getAttribute($field)));
            $excluded = $sum(static fn (AllocationRunLine $line): bool => $line->cost_classification === CostClassification::SHAREHOLDER_COST_EXCLUDED, 'allocated_base_amount');
            $pass = $sum(static fn (AllocationRunLine $line): bool => $line->cost_classification === CostClassification::PASS_THROUGH_NO_MARKUP, 'allocated_base_amount');
            $eligible = $sum(static fn (AllocationRunLine $line): bool => in_array($line->cost_classification, [CostClassification::ELIGIBLE_DIRECT, CostClassification::ELIGIBLE_INDIRECT], true), 'allocated_base_amount');
            $markup = $sum(static fn (AllocationRunLine $line): bool => $line->cost_classification !== CostClassification::SHAREHOLDER_COST_EXCLUDED, 'markup_amount');
            $first = $own->first();

            $rows[] = [
                'agreement_id' => (string) $id,
                'contract_code' => $agreement->contract_code,
                'title' => $agreement->title,
                'recipient_tenant_id' => (string) $agreement->recipient_tenant_id,
                'recipient_name' => $names[(string) $agreement->recipient_tenant_id] ?? null,
                'share_pct' => $first === null ? 0.0 : (float) $first->driver_share_pct,
                'markup_pct' => (float) $agreement->markup_percentage,
                'excluded' => Cents::format($excluded),
                'passthrough' => Cents::format($pass),
                'eligible' => Cents::format($eligible),
                'markup' => Cents::format($markup),
                'recharge' => Cents::format($eligible + $pass + $markup),
            ];
        }

        return $rows;
    }

    /**
     * @param  \Illuminate\Support\Collection<int, AllocationRunLine>  $lines
     * @return list<array<string, mixed>>
     */
    private function costSources($lines): array
    {
        return $lines->groupBy('source_reference_id')->map(static function ($group, $sourceId): array {
            /** @var AllocationRunLine $line */
            $line = $group->first();

            return [
                'source_reference_id' => (string) $sourceId,
                'source_description' => $line->source_description,
                'posting_date' => $line->posting_date?->toDateString(),
                'account_code' => $line->account_code,
                'cost_center_id' => $line->cost_center_id,
                'classification' => $line->cost_classification->value,
                'original_classification' => $line->original_classification?->value,
                'override_note' => $line->override_note,
                'raw_amount' => (string) $line->raw_amount,
            ];
        })->values()->all();
    }

    private function editable(string $runId): AllocationRun
    {
        $run = $this->find($runId);

        if (! in_array($run->status, [RunStatus::DRAFT, RunStatus::SIMULATED], true) || $run->run_type !== RunType::REGULAR) {
            throw TransferPricingException::because('run_not_editable');
        }

        return $run;
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    private function storeLines(AllocationRun $run, array $lines): void
    {
        foreach ($lines as $line) {
            AllocationRunLine::query()->create($line + ['run_id' => $run->getKey()]);
        }
    }

    private function nextCode(int $year): string
    {
        $count = AllocationRun::withTrashed()->where('fiscal_year', $year)->count();

        do {
            $code = sprintf('TP-%d-%04d', $year, ++$count);
        } while (AllocationRun::withTrashed()->where('run_code', $code)->exists());

        return $code;
    }
}
