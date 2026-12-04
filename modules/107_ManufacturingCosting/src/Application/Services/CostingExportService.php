<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Services;

use App\Services\Security\CsvFormulaNeutralizer;
use Barryvdh\DomPDF\Facade\Pdf;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer;
use RuntimeException;

/**
 * Structured exports (CSV, XLSX, PDF, JSON) of the production variance analysis and of the statutory WIP valuation schedule.
 */
final class CostingExportService
{
    public const array FORMATS = ['csv', 'xlsx', 'pdf', 'json'];

    private const array VARIANCE_COLUMNS = [
        'order_number', 'settled_on', 'department_code', 'standard_cost_for_output', 'actual_cost', 'material_usage_variance', 'material_price_variance', 'scrap_yield_variance',
        'labor_efficiency_variance', 'labor_rate_variance', 'machine_efficiency_variance', 'machine_rate_variance', 'subcontracting_variance', 'overhead_absorption_variance', 'total_variance',
    ];

    private const array WIP_COLUMNS = [
        'order_number', 'item_code', 'item_name', 'department_code', 'status', 'direct_production_cost', 'absorbed_industrial_overhead', 'excluded_non_production_cost',
        'production_cost', 'write_down', 'valuation', 'wip_balance',
    ];

    /**
     * @param  array<string, mixed>  $report  the report of GetProductionVarianceAnalysisReportHandler
     * @return array{content: string, filename: string, mime: string}
     */
    public function export(array $report, string $dataset, string $format): array
    {
        [$columns, $rows, $title] = $dataset === 'wip'
            ? [self::WIP_COLUMNS, $report['wip_schedule']['rows'], __('manufacturing_costing.export.title_wip_'.$report['wip_schedule']['standard'])]
            : [self::VARIANCE_COLUMNS, $report['orders'], __('manufacturing_costing.export.title_variance')];

        $data = array_map(static fn (array $row): array => array_map(static fn (string $column): mixed => $row[$column] ?? '', $columns), $rows);
        $name = 'manufacturing-costing-'.$dataset.'-'.now()->format('Ymd');
        $headings = array_map(static fn (string $column): string => __('manufacturing_costing.export.'.$column), $columns);

        return match ($format) {
            'json' => ['content' => (string) json_encode($report, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE), 'filename' => $name.'.json', 'mime' => 'application/json'],
            'csv' => ['content' => $this->csv($headings, $data), 'filename' => $name.'.csv', 'mime' => 'text/csv'],
            'xlsx' => ['content' => $this->xlsx($headings, $data), 'filename' => $name.'.xlsx', 'mime' => 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
            'pdf' => ['content' => Pdf::loadHTML($this->html($headings, $data, $title))->setPaper('a4', 'landscape')->output(), 'filename' => $name.'.pdf', 'mime' => 'application/pdf'],
            default => throw ManufacturingCostingException::unprocessable('unsupported_export_format'),
        };
    }

    /**
     * @param  list<string>  $headings
     * @param  list<list<mixed>>  $data
     */
    private function csv(array $headings, array $data): string
    {
        $handle = fopen('php://temp', 'r+');
        if ($handle === false) {
            throw new RuntimeException('A temporary stream for the export could not be opened.');
        }

        fputcsv($handle, $headings, ';', '"', '\\');
        foreach ($data as $row) {
            fputcsv($handle, array_map(static fn ($value) => is_string($value) ? CsvFormulaNeutralizer::neutralize($value) : $value, $row), ';', '"', '\\');
        }
        rewind($handle);

        return (string) stream_get_contents($handle);
    }

    /**
     * @param  list<string>  $headings
     * @param  list<list<mixed>>  $data
     */
    private function xlsx(array $headings, array $data): string
    {
        $path = tempnam(sys_get_temp_dir(), 'mfc');
        if ($path === false) {
            throw new RuntimeException('A temporary file for the export could not be created.');
        }

        try {
            $writer = new Writer;
            $writer->openToFile($path);
            $writer->addRow(Row::fromValues($headings));
            foreach ($data as $row) {
                $writer->addRow(Row::fromValues(array_map(static fn ($value) => is_string($value) ? CsvFormulaNeutralizer::neutralize($value) : $value, $row)));
            }
            $writer->close();

            return (string) file_get_contents($path);
        } finally {
            @unlink($path);
        }
    }

    /**
     * @param  list<string>  $headings
     * @param  list<list<mixed>>  $data
     */
    private function html(array $headings, array $data, string $title): string
    {
        $head = implode('', array_map(static fn (string $heading): string => '<th>'.e($heading).'</th>', $headings));
        $body = '';
        foreach ($data as $row) {
            $body .= '<tr>'.implode('', array_map(static fn ($value): string => '<td>'.e(is_numeric($value) && str_contains((string) $value, '.') ? number_format((float) $value, 2, '.', "'") : (string) $value).'</td>', $row)).'</tr>';
        }

        return '<html><head><meta charset="utf-8"><style>body{font-family:DejaVu Sans,sans-serif;font-size:8px}table{width:100%;border-collapse:collapse}th,td{border:1px solid #999;padding:2px;text-align:right}th{background:#eee}td:first-child{text-align:left}</style></head><body><h2>'.e($title).'</h2><table><thead><tr>'.$head.'</tr></thead><tbody>'.$body.'</tbody></table></body></html>';
    }
}
