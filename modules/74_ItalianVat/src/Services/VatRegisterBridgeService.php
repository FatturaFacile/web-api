<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Services;

use App\Models\Invoice;
use App\Models\PassiveInvoice;
use Carbon\CarbonImmutable;
use Modules\FiscalRetail\Models\DailyCorrispettivo;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\ItalianVat\Exceptions\ItalianVatException;
use Modules\ItalianVat\Models\VatRegisterEntry;
use Modules\ItalianVat\Models\VatSection;
use Modules\SDI\Enums\TipoDocumento;
use Throwable;

/**
 * Bridge from the documents of the company to the Italian VAT registers (`it_vat_register_entries`): issued sales
 * invoices go to the sales register, received supplier invoices to the purchases register and the closed days of
 * corrispettivi to the receipts register, one line per VAT rate and nature of the document.
 *
 * Every line is identified by its source document, rate and nature, so recording the same document twice adds nothing.
 * A group that cannot be recorded (a zero-rate line without a nature, a period closed by a definitive print) is reported
 * in the result and left out: the register never receives a value that was invented. Self-invoices and integration
 * documents (TD16 to TD29) are recorded by the Esterometro reconciliation and are skipped here.
 */
final class VatRegisterBridgeService
{
    public const string SOURCE_SALES = 'sales_invoice';

    public const string SOURCE_PURCHASE = 'passive_invoice';

    public const string SOURCE_CORRISPETTIVO = 'daily_corrispettivo';

    public function __construct(
        private readonly VatRegisterService $registers,
        private readonly VatSectionService $sections,
    ) {}

    /**
     * @return array{recorded: int, existing: int, skipped: list<array{code: string, params: array<string, scalar|null>}>}
     */
    public function recordSalesInvoice(string $tenantId, string $invoiceId): array
    {
        $result = $this->emptyResult();
        $invoice = Invoice::withoutGlobalScopes()->with('items')->where('tenant_id', $tenantId)->find($invoiceId);

        if ($invoice === null || $invoice->jurisdiction !== 'IT' || $invoice->invoice_type === 'proforma') {
            return $result;
        }

        if (TipoDocumento::ofInvoice($invoice)->isSelfInvoice()) {
            return $result;
        }

        $isCreditNote = $invoice->invoice_type === 'credit_note';
        $groups = $this->group($invoice->items->map(fn ($item): array => [
            'rate' => (string) $item->tax_rate,
            'nature' => $item->natura !== null ? (string) $item->natura : null,
            'net' => (string) $item->line_total,
        ])->all());

        $this->recordGroups($tenantId, $result, VatSectionService::SALES, $isCreditNote ? 'VEN-NC' : 'VEN', $isCreditNote ? 'credit_note' : 'ordinary', self::SOURCE_SALES, (string) $invoice->id, $groups, [
            'entry_date' => CarbonImmutable::parse($invoice->date)->toDateString(),
            'document_date' => CarbonImmutable::parse($invoice->date)->toDateString(),
            'document_number' => (string) $invoice->invoice_number,
            'contact_id' => $invoice->contact_id,
            'counterparty_name' => $invoice->contact?->company_name,
            'counterparty_vat' => $invoice->contact?->vat_number,
        ]);

        return $result;
    }

    /**
     * @return array{recorded: int, existing: int, skipped: list<array{code: string, params: array<string, scalar|null>}>}
     */
    public function recordPassiveInvoice(string $tenantId, string $invoiceId): array
    {
        $result = $this->emptyResult();
        $invoice = PassiveInvoice::withoutGlobalScopes()->with(['lines', 'supplier'])->where('tenant_id', $tenantId)->find($invoiceId);

        if ($invoice === null || $invoice->lines->isEmpty()) {
            return $result;
        }

        $type = TipoDocumento::tryFrom((string) ($invoice->document_type ?: 'TD01'));

        if ($type !== null && $type->isSelfInvoice()) {
            return $result;
        }

        $isCreditNote = $type === TipoDocumento::Td04;
        $groups = $this->group($invoice->lines->map(fn ($line): array => [
            'rate' => (string) $line->tax_rate,
            'nature' => $line->vat_nature !== null && $line->vat_nature !== '' ? (string) $line->vat_nature : null,
            'net' => (string) $line->line_total,
        ])->all());

        $this->recordGroups($tenantId, $result, VatSectionService::PURCHASES, $isCreditNote ? 'ACQ-NC' : 'ACQ', $isCreditNote ? 'credit_note' : 'ordinary', self::SOURCE_PURCHASE, (string) $invoice->id, $groups, [
            'entry_date' => CarbonImmutable::parse($invoice->date)->toDateString(),
            'document_date' => CarbonImmutable::parse($invoice->date)->toDateString(),
            'document_number' => (string) $invoice->invoice_number,
            'contact_id' => $invoice->supplier_id,
            'counterparty_name' => $invoice->supplier?->company_name,
            'counterparty_vat' => $invoice->supplier?->vat_number,
            'deduction_percentage' => '100',
        ]);

        return $result;
    }

    /**
     * The closed days of corrispettivi of a period, to the receipts register.
     *
     * @return array{recorded: int, existing: int, skipped: list<array{code: string, params: array<string, scalar|null>}>}
     */
    public function recordCorrispettivi(string $tenantId, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $result = $this->emptyResult();
        $rows = DailyCorrispettivo::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->whereNotNull('closed_at')
            ->whereDate('business_date', '>=', $from->toDateString())
            ->whereDate('business_date', '<=', $to->toDateString())
            ->orderBy('business_date')
            ->get();

        foreach ($rows as $row) {
            $net = (string) $row->total_net;

            if (! Decimal::isPositive($net)) {
                continue;
            }

            $day = CarbonImmutable::parse($row->business_date)->toDateString();
            $this->recordGroups($tenantId, $result, VatSectionService::RECEIPTS, null, null, self::SOURCE_CORRISPETTIVO, (string) $row->id, [[
                'rate' => (string) $row->tax_rate,
                'nature' => $row->vat_nature !== null && $row->vat_nature !== '' ? (string) $row->vat_nature : null,
                'net' => $net,
                'vat' => (string) $row->total_tax,
            ]], [
                'entry_date' => $day,
                'document_date' => $day,
                'document_number' => 'COR-'.$day,
            ]);
        }

        return $result;
    }

    /**
     * @param  list<array{rate: string, nature: string|null, net: string}>  $lines
     * @return list<array{rate: string, nature: string|null, net: string, vat?: string}>
     */
    private function group(array $lines): array
    {
        $groups = [];

        foreach ($lines as $line) {
            $rate = Decimal::round2($line['rate']);
            $nature = $line['nature'] === '' ? null : $line['nature'];
            $key = $rate.'|'.($nature ?? '');
            $groups[$key] ??= ['rate' => $rate, 'nature' => $nature, 'net' => '0'];
            $groups[$key]['net'] = Decimal::add($groups[$key]['net'], $line['net']);
        }

        return array_values($groups);
    }

    /**
     * @param  array{recorded: int, existing: int, skipped: list<array{code: string, params: array<string, scalar|null>}>}  $result
     * @param  list<array{rate: string, nature: string|null, net: string, vat?: string}>  $groups
     * @param  array<string, mixed>  $common
     */
    private function recordGroups(string $tenantId, array &$result, string $registerType, ?string $sectionCode, ?string $kind, string $sourceType, string $sourceId, array $groups, array $common): void
    {
        $section = $this->sectionFor($tenantId, $registerType, $sectionCode);

        foreach ($groups as $group) {
            $rate = Decimal::round2($group['rate']);
            $net = Decimal::round2($group['net']);
            $nature = Decimal::isZero($rate) ? $group['nature'] : null;

            if ($this->exists($tenantId, $sourceType, $sourceId, $rate, $nature)) {
                $result['existing']++;

                continue;
            }

            if (Decimal::isZero($rate) && $nature === null) {
                $result['skipped'][] = ['code' => 'vat_nature_required', 'params' => ['source' => $sourceType, 'id' => $sourceId, 'rate' => $rate]];

                continue;
            }

            try {
                $this->registers->record($tenantId, null, $common + [
                    'section_id' => $section->id,
                    'document_kind' => $kind ?? $section->document_kind,
                    'taxable_amount' => Decimal::abs($net),
                    'vat_rate' => $rate,
                    'vat_amount' => $group['vat'] ?? Decimal::round2(Decimal::div(Decimal::mul(Decimal::abs($net), $rate), '100')),
                    'vat_nature' => $nature,
                    'source_type' => $sourceType,
                    'source_id' => $sourceId,
                ]);
                $result['recorded']++;
            } catch (ItalianVatException $exception) {
                $result['skipped'][] = ['code' => $exception->errorCode, 'params' => ['source' => $sourceType, 'id' => $sourceId, 'rate' => $rate]];
            } catch (Throwable $exception) {
                report($exception);
                $result['skipped'][] = ['code' => 'record_failed', 'params' => ['source' => $sourceType, 'id' => $sourceId, 'rate' => $rate]];
            }
        }
    }

    private function sectionFor(string $tenantId, string $registerType, ?string $code): VatSection
    {
        $this->sections->ensureDefaults($tenantId);
        $sections = $this->sections->list($tenantId)->where('register_type', $registerType)->where('is_active', true);

        return ($code !== null ? $sections->firstWhere('code', $code) : null)
            ?? $sections->first()
            ?? throw ItalianVatException::notFound('section_not_found');
    }

    private function exists(string $tenantId, string $sourceType, string $sourceId, string $rate, ?string $nature): bool
    {
        return VatRegisterEntry::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->where('source_type', $sourceType)
            ->where('source_id', $sourceId)
            ->where('vat_rate', $rate)
            ->when($nature === null, fn ($query) => $query->whereNull('vat_nature'), fn ($query) => $query->where('vat_nature', $nature))
            ->exists();
    }

    /**
     * @return array{recorded: int, existing: int, skipped: list<array{code: string, params: array<string, scalar|null>}>}
     */
    private function emptyResult(): array
    {
        return ['recorded' => 0, 'existing' => 0, 'skipped' => []];
    }
}
