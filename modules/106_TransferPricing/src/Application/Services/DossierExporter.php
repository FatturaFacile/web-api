<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use App\Contracts\PdfGenerator;
use App\Services\Security\CsvFormulaNeutralizer;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Models\CountryFileDossier;
use Modules\TransferPricing\Models\IntercompanyAgreement;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer;
use RuntimeException;

/**
 * Exports of the dossier: structured JSON, CSV, XLSX and PDF of the Italian country file tables, the Swiss ESTV benefit test dossier and the invoice
 * evidentiary schedule. Headings and labels come from the API translations (lang transfer_pricing.dossier.*).
 */
final class DossierExporter
{
    public const array FORMATS = ['json', 'csv', 'xlsx', 'pdf'];

    public const array SECTIONS = ['all', 'it', 'ch', 'schedule'];

    public function __construct(private readonly PdfGenerator $pdf) {}

    /**
     * @return array{content: string, mime: string, filename: string}
     */
    public function export(CountryFileDossier $dossier, string $format, string $section): array
    {
        if (! in_array($format, self::FORMATS, true) || ! in_array($section, self::SECTIONS, true)) {
            throw TransferPricingException::because('invalid_export');
        }

        $base = 'tp-dossier-'.$dossier->fiscal_year.'-'.strtolower($section).'-'.substr($dossier->checksum, 0, 8);
        $tables = $this->tables($dossier, $section);

        return match ($format) {
            'json' => ['content' => (string) json_encode($this->structured($dossier, $section), JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES), 'mime' => 'application/json', 'filename' => $base.'.json'],
            'csv' => ['content' => $this->csv($tables), 'mime' => 'text/csv; charset=UTF-8', 'filename' => $base.'.csv'],
            'xlsx' => ['content' => $this->xlsx($tables), 'mime' => 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 'filename' => $base.'.xlsx'],
            'pdf' => ['content' => $this->pdf->render('transfer-pricing::dossier', [
                'title' => __('transfer_pricing.dossier.title', ['year' => $dossier->fiscal_year]),
                'meta' => [
                    __('transfer_pricing.dossier.checksum') => $dossier->checksum,
                    __('transfer_pricing.dossier.generated_at') => $dossier->generated_at->format('Y-m-d H:i'),
                    __('transfer_pricing.dossier.status') => __('transfer_pricing.dossier.status_'.strtolower($dossier->status->value)),
                ],
                'tables' => $tables,
                'language' => app()->getLocale(),
            ]), 'mime' => 'application/pdf', 'filename' => $base.'.pdf'],
        };
    }

    /**
     * @return array<string, mixed>
     */
    private function structured(CountryFileDossier $dossier, string $section): array
    {
        $data = [
            'fiscal_year' => $dossier->fiscal_year,
            'checksum' => $dossier->checksum,
            'generated_at' => $dossier->generated_at->toIso8601String(),
        ];

        return $data + match ($section) {
            'it' => ['it_country_file' => $dossier->it_country_file],
            'ch' => ['ch_estv_dossier' => $dossier->ch_estv_dossier],
            'schedule' => ['invoice_schedule' => $dossier->benefit_test_evidence['invoice_schedule'] ?? []],
            default => [
                'it_country_file' => $dossier->it_country_file,
                'ch_estv_dossier' => $dossier->ch_estv_dossier,
                'cost_base_reconciliation' => $dossier->cost_base_reconciliation,
                'benefit_test_evidence' => $dossier->benefit_test_evidence,
            ],
        };
    }

    /**
     * @return list<array{title: string, headers: list<string>, rows: list<list<scalar|null>>}>
     */
    private function tables(CountryFileDossier $dossier, string $section): array
    {
        $it = $dossier->it_country_file;
        $ch = $dossier->ch_estv_dossier;
        $tables = [];

        if ($section === 'all' || $section === 'it') {
            $tables[] = $this->table('it_entities', ['role', 'name', 'country', 'currency', 'vat_number'], $it['entity_structure'] ?? []);
            $tables[] = $this->table('it_transactions', ['contract_code', 'title', 'service_category', 'tp_method', 'jurisdiction_axis', 'markup_percentage', 'recharge_amount', 'currency'], $it['transactions'] ?? []);
            $tables[] = $this->table('it_reconciliation', ['contract_code', 'total_costs', 'excluded_shareholder', 'pass_through', 'eligible_base', 'markup', 'recharge', 'driver', 'driver_share_pct'], $it['cost_base_reconciliation'] ?? []);
            $tables[] = $this->table('it_pli', ['contract_code', 'indicator', 'value', 'q1', 'median', 'q3', 'status'], $it['pli_benchmarks'] ?? []);
        }

        if ($section === 'all' || $section === 'ch') {
            $tables[] = $this->table('ch_benefit_test', ['contract_code', 'description', 'verified'], array_map(static fn (array $row): array => $row + [], $ch['benefit_test'] ?? []));
            $tables[] = $this->table('ch_service_delivery', ['contract_code', 'cost_entries', 'cost_sources', 'period_start', 'period_end', 'total_costs'], $ch['service_delivery'] ?? []);
            $tables[] = $this->table('ch_duplicates', ['contract_code', 'source_reference_id', 'other_run_code'], $ch['duplicate_services'] ?? []);
            $tables[] = $this->table('ch_arm_length', ['contract_code', 'indicator', 'value', 'q1', 'median', 'q3', 'status', 'markup_percentage'], $ch['arm_length_defense'] ?? []);
            $risk = $ch['withholding_tax_risk'] ?? [];
            $tables[] = $this->table('ch_withholding', ['rate', 'at_risk_amount', 'exposure_amount', 'currency', 'reasons'], [$risk]);
        }

        if ($section === 'all' || $section === 'schedule') {
            $codes = IntercompanyAgreement::query()->pluck('contract_code', 'id')->all();
            $rows = array_map(static fn (array $row): array => $row + ['contract_code' => $codes[$row['agreement_id']] ?? ''], $dossier->benefit_test_evidence['invoice_schedule'] ?? []);
            $tables[] = $this->table('schedule', ['contract_code', 'invoice_number', 'net_amount', 'currency', 'status'], $rows);
        }

        return $tables;
    }

    /**
     * @param  list<string>  $columns
     * @param  list<array<string, mixed>>  $rows
     * @return array{title: string, headers: list<string>, rows: list<list<scalar|null>>}
     */
    private function table(string $name, array $columns, array $rows): array
    {
        return [
            'title' => __('transfer_pricing.dossier.table.'.$name),
            'headers' => array_map(static fn (string $column): string => __('transfer_pricing.dossier.column.'.$column), $columns),
            'rows' => array_map(function (array $row) use ($columns): array {
                return array_map(static function (string $column) use ($row): string|int|float|bool|null {
                    $value = $row[$column] ?? null;

                    return is_array($value) ? implode(', ', array_map(static fn (mixed $item): string => is_scalar($item) ? (string) $item : '', $value)) : $value;
                }, $columns);
            }, $rows),
        ];
    }

    /**
     * @param  list<array{title: string, headers: list<string>, rows: list<list<scalar|null>>}>  $tables
     */
    private function csv(array $tables): string
    {
        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            throw new RuntimeException('Cannot open the export buffer.');
        }

        fwrite($stream, "\xEF\xBB\xBF");

        foreach ($tables as $table) {
            fputcsv($stream, [CsvFormulaNeutralizer::neutralize($table['title'])], ';', '"', '');
            fputcsv($stream, array_map(static fn (string $header): string => CsvFormulaNeutralizer::neutralize($header), $table['headers']), ';', '"', '');

            foreach ($table['rows'] as $row) {
                fputcsv($stream, array_map(static fn (mixed $value): string|int|float => is_string($value) ? CsvFormulaNeutralizer::neutralize($value) : (is_bool($value) ? (int) $value : ($value ?? '')), $row), ';', '"', '');
            }

            fputcsv($stream, [], ';', '"', '');
        }

        rewind($stream);
        $content = (string) stream_get_contents($stream);
        fclose($stream);

        return $content;
    }

    /**
     * @param  list<array{title: string, headers: list<string>, rows: list<list<scalar|null>>}>  $tables
     */
    private function xlsx(array $tables): string
    {
        $path = tempnam(sys_get_temp_dir(), 'tpdossier');

        if ($path === false) {
            throw new RuntimeException('Cannot create the export file.');
        }

        try {
            $writer = new Writer;
            $writer->openToFile($path);

            foreach ($tables as $table) {
                $writer->addRow(Row::fromValues([CsvFormulaNeutralizer::neutralize($table['title'])]));
                $writer->addRow(Row::fromValues(array_map(static fn (string $header): string => CsvFormulaNeutralizer::neutralize($header), $table['headers'])));

                foreach ($table['rows'] as $row) {
                    $writer->addRow(Row::fromValues(array_map(static fn (mixed $value): string|int|float|bool|null => is_string($value) ? CsvFormulaNeutralizer::neutralize($value) : $value, $row)));
                }

                $writer->addRow(Row::fromValues([]));
            }

            $writer->close();

            return (string) file_get_contents($path);
        } finally {
            @unlink($path);
        }
    }
}
