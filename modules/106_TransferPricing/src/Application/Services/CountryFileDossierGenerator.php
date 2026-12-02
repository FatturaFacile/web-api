<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use App\Models\Tenant;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Modules\CorporateGroup\Models\Company;
use Modules\TransferPricing\Domain\Enums\CorridorStatus;
use Modules\TransferPricing\Domain\Enums\CostClassification;
use Modules\TransferPricing\Domain\Enums\DossierScope;
use Modules\TransferPricing\Domain\Enums\DossierStatus;
use Modules\TransferPricing\Domain\Enums\RunStatus;
use Modules\TransferPricing\Domain\Enums\RunType;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Domain\Services\Cents;
use Modules\TransferPricing\Domain\Services\CorridorEvaluator;
use Modules\TransferPricing\Models\AllocationRun;
use Modules\TransferPricing\Models\AllocationRunLine;
use Modules\TransferPricing\Models\CountryFileDossier;
use Modules\TransferPricing\Models\IntercompanyAgreement;
use Modules\TransferPricing\Models\RunInvoice;

/**
 * Benefit test evidentiary dossier and country file generator:
 *  - Italian Documentazione Nazionale (Provv. AdE 23/11/2020): entity structure, intercompany transactions, cost plus cost base reconciliation (total
 *    costs, excluded shareholder costs, pass-through, eligible base, mark-up, driver split) and the position of the profit level indicators in the benchmark;
 *  - Swiss ESTV / AFC dossier: benefit test, proof of service delivery, absence of duplicate services and the arm's length defense against the requalification
 *    as a hidden profit distribution (geldwerte Leistung), which triggers the 35% withholding tax (Verrechnungssteuer / imposta preventiva).
 * The dossier of an approved run is locked with the run (its checksum fixes the evidence).
 */
final class CountryFileDossierGenerator
{
    public const int WITHHOLDING_TAX_RATE = 35;

    public function __construct(
        private readonly OecdBenchmarkCorridorService $corridors,
        private readonly CorridorEvaluator $evaluator,
        private readonly AgreementService $agreements,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CountryFileDossier>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return CountryFileDossier::query()
            ->when(! empty($filters['fiscal_year']), fn ($query) => $query->where('fiscal_year', (int) $filters['fiscal_year']))
            ->when(! empty($filters['status']), fn ($query) => $query->where('status', (string) $filters['status']))
            ->orderByDesc('fiscal_year')
            ->orderByDesc('generated_at')
            ->paginate($perPage);
    }

    public function find(string $id): CountryFileDossier
    {
        return CountryFileDossier::query()->find($id) ?? throw TransferPricingException::because('dossier_not_found', [], 404);
    }

    public function forRunId(string $runId): CountryFileDossier
    {
        return CountryFileDossier::query()->where('run_id', $runId)->first() ?? throw TransferPricingException::because('dossier_not_found', [], 404);
    }

    /**
     * Dossier of a run: built and stored; the dossier of an approved run is locked and never rebuilt.
     */
    public function forRun(AllocationRun $run): CountryFileDossier
    {
        $existing = CountryFileDossier::query()->where('run_id', $run->getKey())->first();

        if ($existing?->status === DossierStatus::LOCKED) {
            throw TransferPricingException::because('dossier_locked');
        }

        $content = $this->build([$run], $run->fiscal_year);
        $existing?->forceDelete();

        return $this->store($content, $run->fiscal_year, DossierScope::RUN, (string) $run->getKey());
    }

    /**
     * Dossier of a fiscal year over its invoiced runs; stored only on request.
     *
     * @return CountryFileDossier unsaved when $persist is false
     */
    public function forFiscalYear(int $year, bool $persist): CountryFileDossier
    {
        $runs = AllocationRun::query()->where('fiscal_year', $year)->where('status', RunStatus::INVOICED->value)->orderBy('period_start')->get()->all();

        if ($runs === []) {
            throw TransferPricingException::because('no_ledger_data');
        }

        $content = $this->build($runs, $year);

        if (! $persist) {
            return new CountryFileDossier($this->attributes($content, $year, DossierScope::FISCAL_YEAR, null));
        }

        $existing = CountryFileDossier::query()->where('scope', DossierScope::FISCAL_YEAR->value)->where('fiscal_year', $year)->first();

        if ($existing?->status === DossierStatus::LOCKED) {
            throw TransferPricingException::because('dossier_locked');
        }

        $existing?->forceDelete();

        return $this->store($content, $year, DossierScope::FISCAL_YEAR, null);
    }

    public function lock(CountryFileDossier $dossier, string $userId): CountryFileDossier
    {
        $dossier->fill(['status' => DossierStatus::LOCKED->value, 'locked_at' => now(), 'updated_by' => $userId])->save();

        return $dossier;
    }

    public function verify(string $id, ?string $note, string $userId): CountryFileDossier
    {
        $dossier = $this->find($id);
        $dossier->fill([
            'status' => $dossier->status === DossierStatus::LOCKED ? DossierStatus::LOCKED->value : DossierStatus::VERIFIED->value,
            'verified_by' => $userId,
            'verified_at' => now(),
            'verification_note' => $note,
            'updated_by' => $userId,
        ])->save();

        return $dossier->refresh();
    }

    /**
     * @param  list<AllocationRun>  $runs
     * @return array{it_country_file: array<string, mixed>, ch_estv_dossier: array<string, mixed>, cost_base_reconciliation: list<array<string, mixed>>, benefit_test_evidence: array<string, mixed>}
     */
    private function build(array $runs, int $year): array
    {
        $runIds = array_map(static fn (AllocationRun $run): string => (string) $run->getKey(), $runs);
        $agreementIds = [];

        foreach ($runs as $run) {
            $agreementIds = [...$agreementIds, ...$run->agreement_ids];
        }

        $agreements = IntercompanyAgreement::query()->whereIn('id', array_values(array_unique($agreementIds)))->orderBy('contract_code')->get();
        $names = $this->agreements->entityNames($agreements);
        $lines = AllocationRunLine::query()->whereIn('run_id', $runIds)->get()->groupBy('agreement_id');
        $currency = $runs[0]->currency;

        $structure = [];
        $transactions = [];
        $reconciliation = [];
        $pli = [];
        $benefit = [];
        $delivery = [];
        $duplicates = [];
        $defense = [];
        $contracts = [];
        $atRisk = 0;
        $reasons = [];

        foreach ($agreements as $agreement) {
            $id = (string) $agreement->getKey();
            $figures = $this->figures($lines->get($id, collect()));
            $structure['p|'.$agreement->provider_tenant_id] ??= $this->entity('provider', (string) $agreement->provider_tenant_id, $agreement->provider_company_id, $names);
            $structure['r|'.$agreement->recipient_tenant_id] = $this->entity('recipient', (string) $agreement->recipient_tenant_id, $agreement->recipient_company_id, $names);

            $transactions[] = [
                'agreement_id' => $id, 'contract_code' => $agreement->contract_code, 'title' => $agreement->title,
                'service_category' => $agreement->service_category->value, 'tp_method' => $agreement->tp_method->value,
                'jurisdiction_axis' => $agreement->jurisdiction_axis->value, 'markup_percentage' => (float) $agreement->markup_percentage,
                'recharge_amount' => Cents::format($figures['recharge']), 'currency' => $currency,
            ];

            $reconciliation[] = [
                'agreement_id' => $id, 'contract_code' => $agreement->contract_code,
                'total_costs' => Cents::format($figures['excluded'] + $figures['pass'] + $figures['eligible']),
                'excluded_shareholder' => Cents::format($figures['excluded']), 'pass_through' => Cents::format($figures['pass']),
                'eligible_base' => Cents::format($figures['eligible']), 'markup' => Cents::format($figures['markup']), 'recharge' => Cents::format($figures['recharge']),
                'driver' => $agreement->allocation_driver->value, 'driver_share_pct' => $figures['share'],
            ];

            $indicator = $this->corridors->primaryIndicator($agreement);
            $value = $this->evaluator->indicator($indicator, $figures['markup'], $figures['eligible'], $figures['pass']);
            $corridor = $this->corridors->corridorFor($agreement, $indicator, $year);
            $status = $value === null ? CorridorStatus::NO_DATA : ($corridor === null ? CorridorStatus::NO_BENCHMARK
                : $this->evaluator->status($value, (float) $corridor->q1_value, (float) $corridor->q3_value, (float) config('transfer_pricing.corridor_buffer_pct', 10)));
            $position = [
                'agreement_id' => $id, 'contract_code' => $agreement->contract_code, 'indicator' => $indicator->value, 'value' => $value,
                'q1' => $corridor === null ? null : (float) $corridor->q1_value, 'median' => $corridor === null ? null : (float) $corridor->median_value,
                'q3' => $corridor === null ? null : (float) $corridor->q3_value, 'status' => $status->value,
            ];
            $pli[] = $position;
            $defense[] = $position + ['markup_percentage' => (float) $agreement->markup_percentage];

            $benefit[] = [
                'agreement_id' => $id, 'contract_code' => $agreement->contract_code, 'description' => $agreement->benefit_test_description,
                'verified' => $agreement->benefit_test_verified, 'checklist' => $agreement->benefit_test_checklist ?? $this->agreements->emptyChecklist(),
            ];

            $delivery[] = [
                'agreement_id' => $id, 'contract_code' => $agreement->contract_code, 'cost_entries' => $figures['entries'], 'cost_sources' => $figures['source_types'],
                'period_start' => $figures['from'], 'period_end' => $figures['to'], 'total_costs' => Cents::format($figures['excluded'] + $figures['pass'] + $figures['eligible']),
            ];

            $duplicate = $this->duplicates($id, $runIds, $lines->get($id, collect()));
            $duplicates = [...$duplicates, ...$duplicate['rows']];

            if (! $agreement->benefit_test_verified) {
                $atRisk += $figures['recharge'];
                $reasons['benefit_test_not_verified'] = true;
            }

            if (in_array($status, [CorridorStatus::OUT_OF_RANGE_BELOW_Q1, CorridorStatus::OUT_OF_RANGE_ABOVE_Q3], true) && $corridor !== null) {
                $adjustment = $this->evaluator->adjustmentToMedian($indicator, (float) $corridor->median_value, $figures['markup'], $figures['eligible'], $figures['pass']);
                $atRisk += abs($adjustment['adjustment_cents']);
                $reasons[strtolower($status->value)] = true;
            }

            if ($duplicate['rows'] !== []) {
                $atRisk += $duplicate['cents'];
                $reasons['duplicate_service'] = true;
            }

            $contracts[] = ['agreement_id' => $id, 'contract_code' => $agreement->contract_code, 'title' => $agreement->title, 'has_attachment' => $agreement->contract_attachment_path !== null, 'attachment_path' => $agreement->contract_attachment_path];
        }

        $schedule = RunInvoice::query()->whereIn('run_id', $runIds)->get()->map(static fn (RunInvoice $invoice): array => [
            'run_id' => (string) $invoice->run_id, 'agreement_id' => (string) $invoice->agreement_id, 'recipient_tenant_id' => (string) $invoice->recipient_tenant_id,
            'invoice_number' => $invoice->active_invoice_number, 'net_amount' => (string) $invoice->net_amount, 'currency' => $invoice->currency, 'status' => $invoice->status->value,
        ])->all();

        $runSummary = array_map(static fn (AllocationRun $run): array => ['run_code' => $run->run_code, 'run_type' => $run->run_type->value, 'period_start' => $run->period_start->toDateString(), 'period_end' => $run->period_end->toDateString()], $runs);

        return [
            'it_country_file' => [
                'entity_structure' => array_values($structure),
                'transactions' => $transactions,
                'cost_base_reconciliation' => $reconciliation,
                'pli_benchmarks' => $pli,
            ],
            'ch_estv_dossier' => [
                'benefit_test' => $benefit,
                'service_delivery' => $delivery,
                'duplicate_services' => $duplicates,
                'arm_length_defense' => $defense,
                'withholding_tax_risk' => [
                    'rate' => self::WITHHOLDING_TAX_RATE,
                    'at_risk_amount' => Cents::format($atRisk),
                    'exposure_amount' => Cents::format(Cents::percent($atRisk, self::WITHHOLDING_TAX_RATE)),
                    'currency' => $currency,
                    'reasons' => array_keys($reasons),
                ],
            ],
            'cost_base_reconciliation' => $reconciliation,
            'benefit_test_evidence' => ['invoice_schedule' => $schedule, 'contracts' => $contracts, 'runs' => $runSummary],
        ];
    }

    /**
     * @param  Collection<int, AllocationRunLine>  $lines
     * @return array{excluded: int, pass: int, eligible: int, markup: int, recharge: int, share: float, entries: int, source_types: list<string>, from: string|null, to: string|null}
     */
    private function figures($lines): array
    {
        $excluded = $pass = $eligible = $markup = $recharge = 0;
        $sources = [];
        $types = [];
        $dates = [];

        foreach ($lines as $line) {
            $allocated = Cents::from($line->allocated_base_amount);

            match ($line->cost_classification) {
                CostClassification::SHAREHOLDER_COST_EXCLUDED => $excluded += $allocated,
                CostClassification::PASS_THROUGH_NO_MARKUP => $pass += $allocated,
                default => $eligible += $allocated,
            };

            if ($line->cost_classification !== CostClassification::SHAREHOLDER_COST_EXCLUDED) {
                $markup += Cents::from($line->markup_amount);
            }

            $recharge += Cents::from($line->total_line_amount);

            if ($line->source_reference_type === 'analytical_ledger_entry') {
                $sources[(string) $line->source_reference_id] = true;
                $type = $line->benefit_test_evidence['source_type'] ?? null;

                if ($type !== null) {
                    $types[(string) $type] = true;
                }
            }

            if ($line->posting_date !== null) {
                $dates[] = $line->posting_date->toDateString();
            }
        }

        sort($dates);
        ksort($types);

        return [
            'excluded' => $excluded, 'pass' => $pass, 'eligible' => $eligible, 'markup' => $markup, 'recharge' => $recharge,
            'share' => $lines->isEmpty() ? 0.0 : (float) $lines->first()->driver_share_pct,
            'entries' => count($sources), 'source_types' => array_keys($types), 'from' => $dates[0] ?? null, 'to' => $dates === [] ? null : $dates[count($dates) - 1],
        ];
    }

    /**
     * Costs of the agreement that another approved or invoiced run recharged too: a duplicate service, a risk for the benefit test.
     *
     * @param  list<string>  $runIds
     * @param  Collection<int, AllocationRunLine>  $lines
     * @return array{rows: list<array<string, mixed>>, cents: int}
     */
    private function duplicates(string $agreementId, array $runIds, $lines): array
    {
        $sources = $lines->where('source_reference_type', 'analytical_ledger_entry')->pluck('source_reference_id')->map(static fn (mixed $id): string => (string) $id)->unique()->values()->all();

        if ($sources === []) {
            return ['rows' => [], 'cents' => 0];
        }

        $otherRuns = AllocationRun::query()->whereNotIn('id', $runIds)->whereIn('status', [RunStatus::APPROVED->value, RunStatus::INVOICED->value])
            ->where('run_type', RunType::REGULAR->value)->get()->keyBy(fn (AllocationRun $run): string => (string) $run->getKey());
        $rows = [];
        $cents = 0;

        if ($otherRuns->isEmpty()) {
            return ['rows' => [], 'cents' => 0];
        }

        foreach (AllocationRunLine::query()->whereIn('run_id', $otherRuns->keys())->where('agreement_id', $agreementId)->whereIn('source_reference_id', $sources)->get() as $line) {
            $rows[] = [
                'agreement_id' => $agreementId, 'contract_code' => (string) IntercompanyAgreement::query()->whereKey($agreementId)->value('contract_code'),
                'source_reference_id' => (string) $line->source_reference_id, 'other_run_code' => $otherRuns[(string) $line->run_id]->run_code,
            ];
            $cents += Cents::from($line->allocated_base_amount);
        }

        return ['rows' => $rows, 'cents' => $cents];
    }

    /**
     * @param  array<string, string>  $names
     * @return array<string, mixed>
     */
    private function entity(string $role, string $tenantId, ?string $companyId, array $names): array
    {
        $company = $companyId === null ? null : Company::withoutGlobalScopes()->find($companyId);

        return [
            'role' => $role,
            'tenant_id' => $tenantId,
            'name' => $company?->getAttribute('legal_name') ?? $names[$tenantId] ?? Tenant::withoutGlobalScopes()->whereKey($tenantId)->value('name') ?? $tenantId,
            'country' => $company?->getAttribute('country'),
            'currency' => $company?->getAttribute('currency'),
            'vat_number' => $company?->getAttribute('vat_number'),
        ];
    }

    /**
     * @param  array{it_country_file: array<string, mixed>, ch_estv_dossier: array<string, mixed>, cost_base_reconciliation: list<array<string, mixed>>, benefit_test_evidence: array<string, mixed>}  $content
     * @return array<string, mixed>
     */
    private function attributes(array $content, int $year, DossierScope $scope, ?string $runId): array
    {
        return $content + [
            'run_id' => $runId,
            'fiscal_year' => $year,
            'scope' => $scope->value,
            'status' => DossierStatus::GENERATED->value,
            'checksum' => hash('sha256', (string) json_encode([$content['it_country_file'], $content['ch_estv_dossier'], $content['cost_base_reconciliation']])),
            'generated_at' => now(),
        ];
    }

    /**
     * @param  array{it_country_file: array<string, mixed>, ch_estv_dossier: array<string, mixed>, cost_base_reconciliation: list<array<string, mixed>>, benefit_test_evidence: array<string, mixed>}  $content
     */
    private function store(array $content, int $year, DossierScope $scope, ?string $runId): CountryFileDossier
    {
        return CountryFileDossier::query()->create($this->attributes($content, $year, $scope, $runId));
    }
}
