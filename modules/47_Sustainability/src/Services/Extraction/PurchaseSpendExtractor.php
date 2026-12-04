<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\Sustainability\Support\Decimal;

/**
 * Scope 3 category 1 (purchased goods and services) and category 2 (capital goods) from the supplier invoices of the
 * procurement modules (Mod 048): spend-based, net of VAT, one line per invoice line. Rejected invoices and invoices in another
 * currency than EUR or CHF are left out, and so are the invoices an imported utility bill already accounts for (their
 * document reference), so energy is not counted twice.
 */
final class PurchaseSpendExtractor implements EmissionSourceExtractor
{
    use QueriesSourceTables;

    public function key(): string
    {
        return 'purchases';
    }

    public function extract(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): ExtractionResult
    {
        $result = new ExtractionResult;
        $lines = $this->source('passive_invoice_lines', 'l', $tenantId);

        if ($lines === null || ! Schema::hasTable('passive_invoices')) {
            return $result;
        }

        $accounted = $this->accountedInvoiceIds($tenantId);

        $rows = $lines
            ->join('passive_invoices as i', 'i.id', '=', 'l.passive_invoice_id')
            ->whereNull('i.deleted_at')
            ->where('i.approval_status', '!=', 'rejected')
            ->whereDate('i.date', '>=', $from->toDateString())
            ->whereDate('i.date', '<=', $to->toDateString())
            ->select(['l.id', 'l.line_total', 'l.is_capital_asset', 'i.id as invoice_id', 'i.invoice_number', 'i.date', 'i.currency', 'i.supplier_id'])
            ->get();

        foreach ($rows as $row) {
            if (isset($accounted[(string) $row->invoice_id])) {
                $result->skip("passive_invoice_line:{$row->id}", 'covered_by_utility_bill');

                continue;
            }

            if (! in_array((string) $row->currency, ['EUR', 'CHF'], true)) {
                $result->skip("passive_invoice_line:{$row->id}", 'currency_not_supported');

                continue;
            }

            if ($row->line_total === null || ! Decimal::isPositive((string) $row->line_total)) {
                continue;
            }

            $date = $this->dateOf($row->date);
            $result->add([
                'activity_type' => $row->is_capital_asset ? 'capital_goods' : 'purchased_goods',
                'quantity' => (string) $row->line_total,
                'unit' => (string) $row->currency,
                'activity_date' => $date,
                'region' => $region,
                'source_type' => 'passive_invoice_line',
                'source_id' => (string) $row->id,
                'source_document_number' => (string) $row->invoice_number,
                'source_document_date' => $date,
                'site' => null,
                'reference' => (string) $row->invoice_number,
                'data_quality' => 'estimated',
                'audit_trail_metadata' => [
                    'source_module' => 'procurement',
                    'supplier_id' => $row->supplier_id === null ? null : (string) $row->supplier_id,
                    'passive_invoice_id' => (string) $row->invoice_id,
                    'estimation_method' => 'spend_based',
                ],
            ]);
        }

        return $result;
    }

    /**
     * Supplier invoices an imported utility bill refers to (source document id of the bill).
     *
     * @return array<string, true>
     */
    private function accountedInvoiceIds(string $tenantId): array
    {
        $ids = DB::table('esg_activity_records')
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->where('origin', 'ocr')
            ->whereNotNull('audit_trail_metadata')
            ->pluck('audit_trail_metadata');

        $accounted = [];

        foreach ($ids as $json) {
            $metadata = json_decode((string) $json, true);
            if (is_array($metadata) && isset($metadata['document_id']) && is_string($metadata['document_id'])) {
                $accounted[$metadata['document_id']] = true;
            }
        }

        return $accounted;
    }
}
