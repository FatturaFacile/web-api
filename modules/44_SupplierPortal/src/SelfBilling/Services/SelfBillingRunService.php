<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use App\Contracts\SdiProvider;
use App\Exceptions\BusinessRuleException;
use App\Exceptions\SdiProviderException;
use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\Procurement\Models\Supplier;
use Modules\SDI\Services\SdiFileNamer;
use Modules\SupplierPortal\SelfBilling\Enums\AgreementStatus;
use Modules\SupplierPortal\SelfBilling\Enums\FiscalRegime;
use Modules\SupplierPortal\SelfBilling\Enums\RunStatus;
use Modules\SupplierPortal\SelfBilling\Events\SelfBillingRunIssued;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingEvent;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRunLine;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingSourceLink;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingMath;
use Modules\SupplierPortal\SelfBilling\Support\SourceItem;

/**
 * Billing runs of the self-billing agreements: preview (dry run), creation (the sources are claimed, one billing per
 * source), generation (number, artefacts), issue (SDI transmission or publication to the supplier), cancellation and the
 * scheduled generation. Every step is recorded in the history of the run.
 */
final readonly class SelfBillingRunService
{
    public function __construct(
        private SelfBillingSourceRegistry $sources,
        private SelfBillingTotalsCalculator $totals,
        private SelfBillingNumberingService $numbering,
        private SelfBillingPartyResolver $parties,
        private SelfBillingFatturaPaBuilder $fatturaPa,
        private SelfBillingDocumentRenderer $renderer,
        private SelfBillingArtifactStore $store,
        private SwissRateGuard $swissRates,
        private SdiFileNamer $fileNamer,
        private SdiProvider $sdi,
        private SelfBillingHistory $history,
    ) {}

    /**
     * Dry run: what a run over the period (or over the chosen sources) would bill, with the totals by VAT rate. Nothing
     * is written.
     *
     * @param  list<string>|null  $sourceIds
     * @return array{agreement_id: string, supplier_id: string, period_from: string, period_to: string, currency: string, line_count: int, items: list<array<string, string|null>>, total_net: string, total_tax: string, total_gross: string, vat_breakdown: list<array{rate: string, nature: string|null, legal_reference: string|null, taxable: string, tax: string}>}
     */
    public function preview(SelfBillingAgreement $agreement, CarbonImmutable $from, CarbonImmutable $to, ?array $sourceIds = null): array
    {
        $this->assertPeriod($from, $to);
        $this->assertBillable($agreement, CarbonImmutable::today());
        $items = $this->collect($agreement, $from, $to, $sourceIds);
        $this->assertFiscallyComplete($agreement, $items, CarbonImmutable::today());
        $totals = $this->totals->compute($items, $agreement->vat_legal_reference);

        return [
            'agreement_id' => (string) $agreement->id,
            'supplier_id' => (string) $agreement->supplier_id,
            'period_from' => $from->toDateString(),
            'period_to' => $to->toDateString(),
            'currency' => $agreement->currency,
            'line_count' => count($items),
            'items' => array_map(static fn (SourceItem $item): array => $item->toArray(), $items),
            ...$totals,
        ];
    }

    /**
     * The unbilled sources of an agreement between two dates, with no fiscal checks: the list the buyer picks from.
     *
     * @return list<SourceItem>
     */
    public function unbilled(SelfBillingAgreement $agreement, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $this->assertPeriod($from, $to);

        return $this->sources->for($agreement->sourceTypeEnum())->unbilled($agreement, $from, $to);
    }

    /**
     * Creates a DRAFT run: the sources are claimed for it (a source already claimed by another run is refused) and the
     * lines and totals are fixed. With $generate the run is numbered and its artefacts are stored right away.
     *
     * @param  list<string>|null  $sourceIds
     */
    public function create(SelfBillingAgreement $agreement, CarbonImmutable $from, CarbonImmutable $to, ?array $sourceIds, string $trigger, ?string $actorId, bool $generate = false): SelfBillingRun
    {
        $this->assertPeriod($from, $to);
        $today = CarbonImmutable::today();
        $this->assertBillable($agreement, $today);

        $supplier = Supplier::query()->where('tenant_id', $agreement->tenant_id)->findOrFail($agreement->supplier_id);
        $party = $this->parties->supplier($supplier);
        $this->assertSupplierCountry($agreement, $party->country);

        $items = $this->collect($agreement, $from, $to, $sourceIds);
        $this->assertFiscallyComplete($agreement, $items, $today);
        $totals = $this->totals->compute($items, $agreement->vat_legal_reference);

        try {
            $run = DB::transaction(function () use ($agreement, $from, $to, $items, $totals, $trigger, $actorId, $party): SelfBillingRun {
                $run = SelfBillingRun::query()->create([
                    'tenant_id' => $agreement->tenant_id,
                    'agreement_id' => $agreement->id,
                    'supplier_id' => $agreement->supplier_id,
                    'status' => RunStatus::Draft->value,
                    'trigger' => $trigger,
                    'fiscal_regime' => $agreement->fiscal_regime,
                    'document_type' => $agreement->document_type,
                    'source_type' => $agreement->source_type,
                    'period_from' => $from->toDateString(),
                    'period_to' => $to->toDateString(),
                    'currency' => $agreement->currency,
                    'document_language' => $this->parties->documentLanguage($agreement->document_language, $party, $agreement->fiscal_regime),
                    'line_count' => count($items),
                    'total_net' => $totals['total_net'],
                    'total_tax' => $totals['total_tax'],
                    'total_gross' => $totals['total_gross'],
                    'vat_breakdown' => $totals['vat_breakdown'],
                    'created_by' => $actorId,
                ]);

                foreach ($items as $index => $item) {
                    SelfBillingRunLine::query()->create([
                        'tenant_id' => $agreement->tenant_id,
                        'run_id' => $run->id,
                        'line_number' => $index + 1,
                        'source_kind' => $item->kind,
                        'source_id' => $item->sourceId,
                        'source_header_id' => $item->headerId,
                        'source_reference' => $item->reference,
                        'description' => mb_substr($item->description, 0, 500),
                        'quantity' => $item->quantity,
                        'uom' => $item->uom,
                        'unit_price' => $item->unitPrice,
                        'net_amount' => $item->netAmount,
                        'vat_rate' => $item->vatRate,
                        'vat_nature' => $item->vatNature,
                        'performance_date' => $item->performanceDate,
                    ]);
                    SelfBillingSourceLink::query()->create([
                        'tenant_id' => $agreement->tenant_id,
                        'run_id' => $run->id,
                        'source_kind' => $item->kind,
                        'source_id' => $item->sourceId,
                    ]);
                }

                $this->history->record(SelfBillingEvent::RunSubject, $run, 'run_created', null, RunStatus::Draft->value, $actorId, ['lines' => count($items), 'trigger' => $trigger]);

                return $run;
            });
        } catch (UniqueConstraintViolationException) {
            throw new BusinessRuleException(__('self_billing.errors.source_already_billed'));
        }

        return $generate ? $this->generate($run, $actorId) : $run;
    }

    /**
     * Numbers the document and stores its artefacts (DRAFT ─► GENERATED). With $regenerate a GENERATED run is rebuilt
     * under the same number; an issued run never is.
     */
    public function generate(SelfBillingRun $run, ?string $actorId, bool $regenerate = false): SelfBillingRun
    {
        $run = $this->fresh($run);
        $expected = $regenerate ? RunStatus::Generated : RunStatus::Draft;

        if ($run->statusEnum() !== $expected) {
            throw new BusinessRuleException(__('self_billing.errors.run_status_invalid', ['status' => $run->status, 'expected' => $expected->value]));
        }

        $agreement = $this->agreementOf($run);
        $today = CarbonImmutable::today();
        $this->assertBillable($agreement, $run->document_date !== null ? CarbonImmutable::parse($run->document_date->toDateString()) : $today);

        $run = $this->assignNumber($run, $agreement, $today);
        $lines = $run->lines()->get();
        $items = $lines->map(static fn (SelfBillingRunLine $line): SourceItem => new SourceItem($line->source_kind, $line->source_id, $line->source_header_id, $line->source_reference, $line->description, $line->quantity, $line->uom, $line->unit_price, $line->net_amount, $line->vat_rate, $line->vat_nature, (string) $line->performance_date?->toDateString(), $run->currency))->values()->all();
        $this->assertFiscallyComplete($agreement, $items, CarbonImmutable::parse((string) $run->document_date?->toDateString()));

        $supplier = $this->parties->supplier(Supplier::query()->where('tenant_id', $run->tenant_id)->findOrFail($run->supplier_id));
        $company = $this->parties->company($this->tenant($run));
        $language = (string) ($run->document_language ?: $this->parties->documentLanguage($agreement->document_language, $supplier, $run->fiscal_regime));

        $structured = $this->renderer->structured($run, $agreement, $lines, $supplier, $company, $language);
        $pdf = $this->renderer->pdf($structured);
        $json = (string) json_encode($structured, JSON_THROW_ON_ERROR | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_PRETTY_PRINT);
        $xml = $run->fiscal_regime === FiscalRegime::It->value
            ? $this->fatturaPa->build($run, $agreement, $lines, $supplier, $company, (string) $run->sdi_progressive)
            : $this->renderer->structuredXml($structured);

        $storedXml = $this->store->put($run, 'xml', $xml);
        $storedPdf = $this->store->put($run, 'pdf', $pdf);
        $storedJson = $this->store->put($run, 'json', $json);

        return DB::transaction(function () use ($run, $actorId, $regenerate, $structured, $storedXml, $storedPdf, $storedJson, $language): SelfBillingRun {
            $locked = SelfBillingRun::query()->whereKey($run->id)->lockForUpdate()->firstOrFail();
            $from = $locked->status;
            $locked->forceFill([
                'status' => RunStatus::Generated->value,
                'document_language' => $language,
                'structured_document' => $structured,
                'payment_reference' => $structured['payment']['reference'] ?? null,
                'storage_disk' => $this->store->disk(),
                'xml_path' => $storedXml['path'],
                'xml_sha256' => $storedXml['sha256'],
                'pdf_path' => $storedPdf['path'],
                'pdf_sha256' => $storedPdf['sha256'],
                'json_path' => $storedJson['path'],
                'generated_at' => now(),
                'generated_by' => $actorId,
                'generation_count' => $locked->generation_count + 1,
                'sdi_error' => null,
            ])->save();
            $this->history->record(SelfBillingEvent::RunSubject, $locked, $regenerate ? 'run_regenerated' : 'run_generated', $from, RunStatus::Generated->value, $actorId, ['number' => $locked->document_number, 'xml_sha256' => $storedXml['sha256']]);

            return $locked;
        });
    }

    /**
     * Issues a GENERATED run. Italy: the FatturaPA file is handed over to the SDI channel of the company; the run is
     * issued only when the channel accepts the file, so a failure leaves it GENERATED to try again. Switzerland: the
     * document is published to the supplier on its portal.
     */
    public function issue(SelfBillingRun $run, ?string $actorId): SelfBillingRun
    {
        $run = $this->fresh($run);

        if ($run->statusEnum() !== RunStatus::Generated) {
            throw new BusinessRuleException(__('self_billing.errors.run_status_invalid', ['status' => $run->status, 'expected' => RunStatus::Generated->value]));
        }

        $agreement = $this->agreementOf($run);

        if (! in_array($agreement->status, [AgreementStatus::Active->value, AgreementStatus::Expired->value], true)) {
            throw new BusinessRuleException(__('self_billing.errors.agreement_not_active', ['status' => $agreement->status]));
        }

        $sdiIdentifier = null;

        if ($run->fiscal_regime === FiscalRegime::It->value) {
            $xml = $this->store->get($run, 'xml');

            if ($xml === null || $run->sdi_file_name === null) {
                throw new BusinessRuleException(__('self_billing.errors.artifact_missing'));
            }

            try {
                $sdiIdentifier = (string) ($this->sdi->send($run->sdi_file_name, $xml)['uuid'] ?? '');
            } catch (SdiProviderException $exception) {
                DB::transaction(function () use ($run, $actorId, $exception): void {
                    $run->forceFill(['sdi_status' => SelfBillingRun::SdiFailed, 'sdi_error' => mb_substr($exception->getMessage(), 0, 1000)])->save();
                    $this->history->record(SelfBillingEvent::RunSubject, $run, 'sdi_failed', $run->status, $run->status, $actorId, ['file' => $run->sdi_file_name]);
                });

                throw new BusinessRuleException(__('self_billing.errors.sdi_transmission_failed', ['error' => $exception->getMessage()]));
            }
        }

        $issued = DB::transaction(function () use ($run, $actorId, $sdiIdentifier): SelfBillingRun {
            $locked = SelfBillingRun::query()->whereKey($run->id)->lockForUpdate()->firstOrFail();
            $locked->forceFill([
                'status' => RunStatus::Issued->value,
                'issued_at' => now(),
                'issued_by' => $actorId,
                'sdi_status' => $sdiIdentifier !== null ? SelfBillingRun::SdiSent : null,
                'sdi_sent_at' => $sdiIdentifier !== null ? now() : null,
                'sdi_identifier' => $sdiIdentifier !== null && $sdiIdentifier !== '' ? $sdiIdentifier : null,
                'sdi_error' => null,
            ])->save();
            $this->history->record(SelfBillingEvent::RunSubject, $locked, 'run_issued', RunStatus::Generated->value, RunStatus::Issued->value, $actorId, ['number' => $locked->document_number, 'sdi_file' => $locked->sdi_file_name]);

            return $locked;
        });

        event(new SelfBillingRunIssued((string) $issued->tenant_id, (string) $issued->id, (string) $issued->agreement_id, (string) $issued->supplier_id, (string) $issued->document_number, (string) $issued->fiscal_regime, (string) $issued->total_gross, (string) $issued->currency));

        return $issued;
    }

    /**
     * Cancels a run that is not accepted by the tax authority: DRAFT, GENERATED, a Swiss document, or an Italian one
     * that SDI rejected or that was never delivered. Its sources are released for a new run. An Italian document that SDI
     * received (sent, delivered or accepted) can only be corrected with a credit note, which this procedure does not
     * issue: the cancellation is refused with a clear error.
     */
    public function cancel(SelfBillingRun $run, string $reason, ?string $actorId): SelfBillingRun
    {
        $run = $this->fresh($run);

        if ($run->statusEnum() === RunStatus::Cancelled) {
            throw new BusinessRuleException(__('self_billing.errors.run_already_cancelled'));
        }

        if ($run->statusEnum() === RunStatus::Issued && $run->fiscal_regime === FiscalRegime::It->value && in_array($run->sdi_status, SelfBillingRun::SdiLockedStates, true)) {
            throw new BusinessRuleException(__('self_billing.errors.cancel_after_sdi'));
        }

        return DB::transaction(function () use ($run, $reason, $actorId): SelfBillingRun {
            $locked = SelfBillingRun::query()->whereKey($run->id)->lockForUpdate()->firstOrFail();
            $from = $locked->status;
            $number = $locked->document_number;
            // A number that reached the supplier (Swiss document) or SDI and was not rejected stays used, as a voided document.
            $reusable = $from !== RunStatus::Issued->value || ($locked->fiscal_regime === FiscalRegime::It->value && in_array($locked->sdi_status, [SelfBillingRun::SdiRejected, SelfBillingRun::SdiFailed], true));
            $released = $reusable && $this->numbering->release($locked);

            SelfBillingSourceLink::query()->where('run_id', $locked->id)->forceDelete();

            $attributes = ['status' => RunStatus::Cancelled->value, 'cancelled_at' => now(), 'cancelled_by' => $actorId, 'cancel_reason' => $reason];

            if ($released) {
                // The number went back to the series: the cancelled run no longer holds it, so the next document can use it.
                $attributes += ['document_number' => null, 'sequence_number' => null];
            }

            $locked->forceFill($attributes)->save();
            $this->history->record(SelfBillingEvent::RunSubject, $locked, 'run_cancelled', $from, RunStatus::Cancelled->value, $actorId, ['number' => $number, 'number_released' => $released]);

            return $locked;
        });
    }

    /**
     * Records what SDI answered about an issued Italian document: DELIVERED, ACCEPTED or REJECTED (with the reason).
     */
    public function recordSdiOutcome(SelfBillingRun $run, string $outcome, ?string $message, ?string $actorId): SelfBillingRun
    {
        $run = $this->fresh($run);

        if ($run->statusEnum() !== RunStatus::Issued || $run->fiscal_regime !== FiscalRegime::It->value) {
            throw new BusinessRuleException(__('self_billing.errors.sdi_outcome_not_applicable'));
        }

        return DB::transaction(function () use ($run, $outcome, $message, $actorId): SelfBillingRun {
            $run->forceFill(['sdi_status' => $outcome, 'sdi_outcome_at' => now(), 'sdi_error' => $outcome === SelfBillingRun::SdiRejected ? mb_substr((string) $message, 0, 1000) : null])->save();
            $this->history->record(SelfBillingEvent::RunSubject, $run, 'sdi_'.strtolower($outcome), $run->status, $run->status, $actorId, ['file' => $run->sdi_file_name]);

            return $run;
        });
    }

    /**
     * Generates the run of an agreement that is due: everything unbilled up to $date (the period of the document is the
     * span of the performance dates). An agreement with nothing to bill only moves its schedule forward.
     */
    public function runScheduled(SelfBillingAgreement $agreement, CarbonImmutable $date): ?SelfBillingRun
    {
        $items = $this->sources->for($agreement->sourceTypeEnum())->unbilled($agreement, CarbonImmutable::parse($agreement->effective_from->toDateString()), $date);
        $run = null;

        if ($items !== []) {
            $dates = array_map(static fn (SourceItem $item): string => $item->performanceDate, $items);
            sort($dates);
            $run = $this->create($agreement, CarbonImmutable::parse($dates[0]), CarbonImmutable::parse((string) end($dates)), array_map(static fn (SourceItem $item): string => $item->sourceId, $items), 'SCHEDULED', null, true);
        }

        $agreement->forceFill([
            'last_run_at' => now(),
            'last_period_to' => $date->toDateString(),
            'next_run_on' => $agreement->frequencyEnum()->nextRunAfter($date)?->toDateString(),
        ])->save();

        return $run;
    }

    /**
     * @return Collection<int, SelfBillingEvent>
     */
    public function history(SelfBillingRun $run): Collection
    {
        return SelfBillingEvent::query()
            ->where('tenant_id', $run->tenant_id)
            ->where('subject_type', SelfBillingEvent::RunSubject)
            ->where('subject_id', $run->id)
            ->orderBy('created_at')
            ->orderBy('id')
            ->get();
    }

    /**
     * @param  list<string>|null  $sourceIds
     * @return list<SourceItem>
     */
    private function collect(SelfBillingAgreement $agreement, CarbonImmutable $from, CarbonImmutable $to, ?array $sourceIds): array
    {
        $source = $this->sources->for($agreement->sourceTypeEnum());
        $items = $sourceIds !== null ? $source->unbilledByIds($agreement, $sourceIds) : $source->unbilled($agreement, $from, $to);

        if ($items === []) {
            throw new BusinessRuleException(__('self_billing.errors.no_billable_sources'));
        }

        return $items;
    }

    /**
     * Reserves the number (and, for Italy, the SDI file name) of a run that has none yet, and fixes the document date and
     * the payment due date. A run that already has a number keeps it, so generating again never consumes the series.
     */
    private function assignNumber(SelfBillingRun $run, SelfBillingAgreement $agreement, CarbonImmutable $today): SelfBillingRun
    {
        if ($run->document_number !== null) {
            return $run;
        }

        $isItaly = $run->fiscal_regime === FiscalRegime::It->value;
        $file = $isItaly ? $this->fileNamer->next($this->tenant($run)) : null;

        return DB::transaction(function () use ($run, $agreement, $today, $file): SelfBillingRun {
            $locked = SelfBillingRun::query()->whereKey($run->id)->lockForUpdate()->firstOrFail();

            if ($locked->document_number !== null) {
                return $locked;
            }

            $reserved = $this->numbering->reserve($agreement, $today);
            $locked->forceFill([
                'document_number' => $reserved['number'],
                'document_date' => $today->toDateString(),
                'sequence_year' => $reserved['year'],
                'sequence_number' => $reserved['sequence'],
                'payment_due_date' => $today->addDays($agreement->payment_terms_days)->toDateString(),
                'sdi_file_name' => $file['file_name'] ?? null,
                'sdi_progressive' => $file['progressive'] ?? null,
            ])->save();

            return $locked;
        });
    }

    private function assertPeriod(CarbonImmutable $from, CarbonImmutable $to): void
    {
        if ($from->greaterThan($to)) {
            throw new BusinessRuleException(__('self_billing.errors.period_invalid'));
        }

        if ($from->diffInDays($to) > (int) config('self_billing.max_period_days')) {
            throw new BusinessRuleException(__('self_billing.errors.period_too_long', ['days' => (int) config('self_billing.max_period_days')]));
        }
    }

    private function assertBillable(SelfBillingAgreement $agreement, CarbonImmutable $date): void
    {
        if ($agreement->status !== AgreementStatus::Active->value) {
            throw new BusinessRuleException(__('self_billing.errors.agreement_not_active', ['status' => $agreement->status]));
        }

        if (! $agreement->isBillableOn($date)) {
            throw new BusinessRuleException(__('self_billing.errors.agreement_outside_validity'));
        }
    }

    private function assertSupplierCountry(SelfBillingAgreement $agreement, string $country): void
    {
        if ($country !== $agreement->fiscal_regime) {
            throw new BusinessRuleException(__('self_billing.errors.supplier_country_mismatch', ['regime' => $agreement->fiscal_regime, 'country' => $country]));
        }
    }

    /**
     * Italy: every line without VAT states its nature. Switzerland: every rate is one the company configured.
     *
     * @param  list<SourceItem>  $items
     */
    private function assertFiscallyComplete(SelfBillingAgreement $agreement, array $items, CarbonImmutable $date): void
    {
        if ($agreement->fiscal_regime === FiscalRegime::Ch->value) {
            $this->swissRates->assertConfigured((string) $agreement->tenant_id, $date, $items);

            return;
        }

        foreach ($items as $item) {
            if (Decimal::isZero(SelfBillingMath::rate($item->vatRate)) && ($item->vatNature === null || $item->vatNature === '')) {
                throw new BusinessRuleException(__('self_billing.errors.vat_nature_missing', ['line' => (string) $item->reference]));
            }
        }
    }

    private function agreementOf(SelfBillingRun $run): SelfBillingAgreement
    {
        return SelfBillingAgreement::query()->where('tenant_id', $run->tenant_id)->findOrFail($run->agreement_id);
    }

    private function tenant(SelfBillingRun $run): Tenant
    {
        return Tenant::query()->findOrFail($run->tenant_id);
    }

    private function fresh(SelfBillingRun $run): SelfBillingRun
    {
        return SelfBillingRun::query()->where('tenant_id', $run->tenant_id)->findOrFail($run->id);
    }
}
