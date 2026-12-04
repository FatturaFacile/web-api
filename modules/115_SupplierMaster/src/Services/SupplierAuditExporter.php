<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use App\Models\Tenant;
use App\Services\Security\CsvFormulaNeutralizer;
use Barryvdh\DomPDF\Facade\Pdf;
use InvalidArgumentException;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Models\SupplierProfile;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer;
use RuntimeException;

/**
 * Audit-compliant export of the supplier registry: master data, Swiss and Italian fiscal identifiers, qualification
 * status, the certification validity matrix and the current and historical vendor rating, as CSV, Excel or PDF. Every file
 * carries the generation timestamp, the identity of the user and the filters that were applied.
 */
final readonly class SupplierAuditExporter
{
    public function __construct(
        private SupplierRegistryQuery $registry,
        private CertificationService $certifications,
        private VendorRatingService $ratings,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @param  array{name: string, email: ?string}  $user
     * @return array{content: string, mime: string, extension: string}
     */
    public function export(string $format, array $filters, array $user, string $locale, ?string $tenantId): array
    {
        $report = $this->report($filters, $user, $tenantId);

        return match ($format) {
            'csv' => ['content' => $this->csv($report, $locale), 'mime' => 'text/csv; charset=UTF-8', 'extension' => 'csv'],
            'xlsx' => ['content' => $this->xlsx($report, $locale), 'mime' => 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 'extension' => 'xlsx'],
            'pdf' => ['content' => $this->pdf($report, $locale), 'mime' => 'application/pdf', 'extension' => 'pdf'],
            default => throw new InvalidArgumentException("Unsupported export format {$format}."),
        };
    }

    /**
     * @param  array<string, mixed>  $filters
     * @param  array{name: string, email: ?string}  $user
     * @return array{meta: array{generated_at: string, user: string, filters: string, company: string}, types: list<string>, suppliers: list<array<string, mixed>>}
     */
    public function report(array $filters, array $user, ?string $tenantId): array
    {
        $suppliers = $this->registry->builder($filters)->get();
        $rows = $this->registry->rows($suppliers)->keyBy('id');
        $profiles = SupplierProfile::query()->whereIn('supplier_id', $suppliers->pluck('id'))->get()->keyBy('supplier_id');
        $types = [];
        $out = [];

        foreach ($suppliers as $supplier) {
            /** @var Supplier $supplier */
            $matrix = $this->certifications->matrix($supplier);
            $profile = $profiles->get($supplier->id);
            $history = $this->ratings->history($supplier, 12);

            foreach ($matrix as $cell) {
                $types[$cell['document_type']] = true;
            }

            $out[] = $rows->get($supplier->id) + [
                'legal_form' => $profile?->legal_form,
                'legal_seat' => $profile?->legal_seat,
                'sdi_code' => $profile?->sdi_code,
                'pec_email' => $profile?->pec_email,
                'regime_fiscale' => $profile?->regime_fiscale,
                'split_payment' => (bool) $profile?->split_payment,
                'withholding_enabled' => (bool) $profile?->withholding_enabled,
                'suva_status' => $profile?->suva_status,
                'avs_status' => $profile?->avs_status,
                'matrix' => collect($matrix)->keyBy('document_type')->all(),
                'history' => $history->map(static fn ($snapshot): array => ['date' => $snapshot->calculated_at->toDateString(), 'score' => (float) $snapshot->score, 'tier' => $snapshot->tier])->all(),
            ];
        }

        return [
            'meta' => [
                'generated_at' => now()->toIso8601String(),
                'user' => trim($user['name'].($user['email'] !== null ? ' <'.$user['email'].'>' : '')),
                'filters' => $filters === [] ? '-' : json_encode(array_filter($filters, static fn (mixed $value): bool => $value !== null && $value !== ''), JSON_THROW_ON_ERROR | JSON_UNESCAPED_UNICODE),
                'company' => $this->company($tenantId),
            ],
            'types' => array_keys($types),
            'suppliers' => $out,
        ];
    }

    /**
     * @param  array{meta: array<string, string>, types: list<string>, suppliers: list<array<string, mixed>>}  $report
     * @return list<string>
     */
    private function headers(array $report, string $locale): array
    {
        $base = ['code', 'company_name', 'country', 'supplier_type', 'status', 'uid', 'vat_number', 'partita_iva', 'codice_fiscale', 'iban', 'qr_iban', 'sdi_code', 'regime_fiscale', 'split_payment', 'withholding', 'rating_score', 'rating_tier', 'po_blocked', 'rating_history'];
        $headers = array_map(fn (string $key): string => $this->label($key, $locale), $base);

        foreach ($report['types'] as $type) {
            $headers[] = __("supplier_master.document_type.{$type}", [], $locale);
        }

        return $headers;
    }

    /**
     * @param  array<string, mixed>  $supplier
     * @param  list<string>  $types
     * @return list<string|float|int|null>
     */
    private function line(array $supplier, array $types, string $locale): array
    {
        $yes = $this->label('yes', $locale);
        $no = $this->label('no', $locale);
        $history = implode('; ', array_map(static fn (array $point): string => $point['date'].' '.number_format($point['score'], 2, '.', '').' '.$point['tier'], $supplier['history']));
        $line = [
            $supplier['supplier_code'], $supplier['company_name'], $supplier['country_code'], $supplier['supplier_type'] === null ? '' : __("supplier_master.supplier_type.{$supplier['supplier_type']}", [], $locale),
            __("supplier_master.master_status.{$supplier['master_status']}", [], $locale),
            $supplier['uid_number'], $supplier['vat_number'], $supplier['partita_iva'], $supplier['codice_fiscale'], $supplier['iban'], $supplier['is_qr_iban'] ? $yes : $no,
            $supplier['sdi_code'], $supplier['regime_fiscale'], $supplier['split_payment'] ? $yes : $no, $supplier['withholding_enabled'] ? $yes : $no,
            $supplier['rating_score'], $supplier['rating_tier'], $supplier['po_blocked'] ? $yes : $no, $history,
        ];

        $line = array_map(static fn (mixed $value): mixed => is_string($value) ? CsvFormulaNeutralizer::neutralize($value) : $value, $line);

        foreach ($types as $type) {
            $cell = $supplier['matrix'][$type] ?? null;
            $line[] = $cell === null ? '' : __("supplier_master.certification_state.{$cell['state']}", [], $locale).($cell['expires_at'] === null ? '' : ' ('.$cell['expires_at'].')');
        }

        return $line;
    }

    /**
     * @param  array{meta: array<string, string>, types: list<string>, suppliers: list<array<string, mixed>>}  $report
     */
    private function csv(array $report, string $locale): string
    {
        $handle = fopen('php://temp', 'w+');

        if ($handle === false) {
            throw new RuntimeException('The export buffer could not be opened.');
        }

        fwrite($handle, "\xEF\xBB\xBF");

        foreach ($this->metaRows($report['meta'], $locale) as $row) {
            fputcsv($handle, $row, ';', '"', '\\');
        }

        fputcsv($handle, $this->headers($report, $locale), ';', '"', '\\');

        foreach ($report['suppliers'] as $supplier) {
            fputcsv($handle, $this->line($supplier, $report['types'], $locale), ';', '"', '\\');
        }

        rewind($handle);

        return (string) stream_get_contents($handle);
    }

    /**
     * @param  array{meta: array<string, string>, types: list<string>, suppliers: list<array<string, mixed>>}  $report
     */
    private function xlsx(array $report, string $locale): string
    {
        $path = tempnam(sys_get_temp_dir(), 'smx');

        if ($path === false) {
            throw new RuntimeException('A temporary file for the supplier export could not be created.');
        }

        try {
            $writer = new Writer;
            $writer->openToFile($path);
            $writer->getCurrentSheet()->setName(mb_substr($this->label('title', $locale), 0, 31));

            foreach ($this->metaRows($report['meta'], $locale) as $row) {
                $writer->addRow(Row::fromValues($row));
            }

            $writer->addRow(Row::fromValues($this->headers($report, $locale)));

            foreach ($report['suppliers'] as $supplier) {
                $writer->addRow(Row::fromValues($this->line($supplier, $report['types'], $locale)));
            }

            $writer->addNewSheetAndMakeItCurrent()->setName(mb_substr($this->label('rating_history', $locale), 0, 31));
            $writer->addRow(Row::fromValues([$this->label('code', $locale), $this->label('company_name', $locale), $this->label('date', $locale), $this->label('rating_score', $locale), $this->label('rating_tier', $locale)]));

            foreach ($report['suppliers'] as $supplier) {
                foreach ($supplier['history'] as $point) {
                    $writer->addRow(Row::fromValues([CsvFormulaNeutralizer::neutralize((string) $supplier['supplier_code']), CsvFormulaNeutralizer::neutralize((string) $supplier['company_name']), $point['date'], $point['score'], $point['tier']]));
                }
            }

            $writer->close();

            return (string) file_get_contents($path);
        } finally {
            @unlink($path);
        }
    }

    /**
     * @param  array{meta: array<string, string>, types: list<string>, suppliers: list<array<string, mixed>>}  $report
     */
    private function pdf(array $report, string $locale): string
    {
        $html = view('supplier-master::audit-report', [
            'report' => $report,
            'locale' => $locale,
            'labels' => collect(['title', 'generated_at', 'generated_by', 'filters', 'company', 'code', 'company_name', 'country', 'status', 'uid', 'partita_iva', 'rating_score', 'rating_tier', 'po_blocked', 'certifications', 'rating_history', 'yes', 'no'])
                ->mapWithKeys(fn (string $key): array => [$key => $this->label($key, $locale)])->all(),
        ])->render();

        return Pdf::loadHTML($html)->setPaper('a4', 'landscape')->output();
    }

    /**
     * @param  array<string, string>  $meta
     * @return list<list<string>>
     */
    private function metaRows(array $meta, string $locale): array
    {
        return [
            [$this->label('title', $locale), CsvFormulaNeutralizer::neutralize($meta['company'])],
            [$this->label('generated_at', $locale), $meta['generated_at'], $this->label('generated_by', $locale), CsvFormulaNeutralizer::neutralize($meta['user'])],
            [$this->label('filters', $locale), CsvFormulaNeutralizer::neutralize($meta['filters'])],
            [],
        ];
    }

    private function label(string $key, string $locale): string
    {
        return __('supplier_master.export.'.$key, [], $locale);
    }

    private function company(?string $tenantId): string
    {
        return $tenantId === null ? '' : (string) (Tenant::query()->whereKey($tenantId)->value('legal_name') ?: Tenant::query()->whereKey($tenantId)->value('name'));
    }
}
