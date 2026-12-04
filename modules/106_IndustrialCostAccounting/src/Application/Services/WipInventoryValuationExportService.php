<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Services;

use App\Services\Security\CsvFormulaNeutralizer;
use Barryvdh\DomPDF\Facade\Pdf;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\IndustrialCostAccounting\Application\Commands\GenerateWipInventoryValuationCommand;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Exceptions\IndustrialCostException;
use Modules\IndustrialCostAccounting\Models\WipInventoryValuation;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer;
use RuntimeException;

/**
 * Year-end valuation of the work in process and finished goods. OIC 13 (Italy): direct cost plus the industrial overhead at normal capacity, with the
 * sub-activity cost and the administrative / commercial overhead shown as excluded. CO / Swiss GAAP FER (Switzerland): Herstellkosten, with the
 * Selbstkosten tier above. The unit costs of a line are per completed unit; a WIP line is valued at its completion percentage.
 */
final class WipInventoryValuationExportService
{
    public const array FORMATS = ['csv', 'json', 'xlsx', 'pdf'];

    private const array COLUMNS = [
        'product_label', 'item_type', 'quantity', 'completion_percentage', 'direct_cost_component', 'indirect_industrial_overhead_component',
        'excluded_sub_activity_cost', 'excluded_admin_commercial_cost', 'unit_valuation', 'total_valuation',
    ];

    public function __construct(private readonly MethodologyResolver $methodologies) {}

    /**
     * @return Collection<int, WipInventoryValuation>
     */
    public function generate(GenerateWipInventoryValuationCommand $command): Collection
    {
        $strategy = $this->methodologies->for($command->standard);

        return DB::transaction(function () use ($command, $strategy): Collection {
            WipInventoryValuation::query()
                ->where('fiscal_year', $command->year)->where('period_month', $command->month)
                ->where('accounting_standard', $command->standard->value)->whereNull('exported_at')->get()->each->delete();

            $rows = new Collection;

            foreach ($command->lines as $line) {
                $quantity = (float) $line['quantity'];
                $factor = (float) ($line['completion_percentage'] ?? 100) / 100;
                $utilization = (float) ($line['capacity_utilization'] ?? 1.0);
                $absorbed = $strategy->absorbFixedOverhead((float) ($line['fixed_overhead_unit'] ?? 0), 1.0, $utilization);
                $overhead = (float) ($line['variable_overhead_unit'] ?? 0) + $absorbed['absorbed_fixed'];
                $structure = $strategy->costStructure((float) ($line['direct_cost_unit'] ?? 0), $overhead, $absorbed['sub_activity'], (float) ($line['admin_commercial_unit'] ?? 0));
                $scale = $quantity * $factor;

                $rows->push(WipInventoryValuation::query()->create([
                    'fiscal_year' => $command->year,
                    'period_month' => $command->month,
                    'accounting_standard' => $command->standard,
                    'warehouse_id' => $line['warehouse_id'] ?? null,
                    'product_id' => $line['product_id'] ?? null,
                    'product_label' => $line['product_label'] ?? null,
                    'item_type' => $line['item_type'],
                    'quantity' => $quantity,
                    'completion_percentage' => $factor * 100,
                    'direct_cost_component' => round((float) ($line['direct_cost_unit'] ?? 0) * $scale, 4),
                    'indirect_industrial_overhead_component' => round($structure['capitalized_overhead'] * $scale, 4),
                    'excluded_sub_activity_cost' => round($structure['excluded_sub_activity'] * $scale, 4),
                    'excluded_admin_commercial_cost' => round($structure['excluded_admin_commercial'] * $scale, 4),
                    'unit_valuation' => round($structure['inventory_cost'] * $factor, 6),
                    'total_valuation' => round($structure['inventory_cost'] * $scale, 4),
                    'created_by' => $command->createdBy,
                ]));
            }

            return $rows;
        });
    }

    /**
     * @return array{content: string, filename: string, mime: string}
     */
    public function export(int $year, int $month, AccountingStandard $standard, string $format): array
    {
        $rows = WipInventoryValuation::query()
            ->where('fiscal_year', $year)->where('period_month', $month)->where('accounting_standard', $standard->value)
            ->orderBy('item_type')->orderBy('product_label')->get();

        if ($rows->isEmpty()) {
            throw IndustrialCostException::notFound('valuation_not_found');
        }

        $name = sprintf('wip-valuation-%s-%04d-%02d', strtolower($standard->value), $year, $month);
        $data = $rows->map(static fn (WipInventoryValuation $r): array => [
            'product_label' => (string) $r->product_label,
            'item_type' => $r->item_type->value,
            'quantity' => (float) $r->quantity,
            'completion_percentage' => (float) $r->completion_percentage,
            'direct_cost_component' => (float) $r->direct_cost_component,
            'indirect_industrial_overhead_component' => (float) $r->indirect_industrial_overhead_component,
            'excluded_sub_activity_cost' => (float) $r->excluded_sub_activity_cost,
            'excluded_admin_commercial_cost' => (float) $r->excluded_admin_commercial_cost,
            'unit_valuation' => (float) $r->unit_valuation,
            'total_valuation' => (float) $r->total_valuation,
        ])->all();

        $result = match ($format) {
            'json' => ['content' => (string) json_encode(['standard' => $standard->value, 'year' => $year, 'month' => $month, 'lines' => $data, 'total' => round(array_sum(array_column($data, 'total_valuation')), 4)], JSON_PRETTY_PRINT), 'filename' => $name.'.json', 'mime' => 'application/json'],
            'csv' => ['content' => $this->csv($data), 'filename' => $name.'.csv', 'mime' => 'text/csv'],
            'xlsx' => ['content' => $this->xlsx($data), 'filename' => $name.'.xlsx', 'mime' => 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
            'pdf' => ['content' => Pdf::loadHTML($this->html($data, $standard, $year, $month))->setPaper('a4', 'landscape')->output(), 'filename' => $name.'.pdf', 'mime' => 'application/pdf'],
            default => throw IndustrialCostException::unprocessable('unsupported_export_format'),
        };

        WipInventoryValuation::query()->whereIn('id', $rows->modelKeys())->update(['exported_at' => now()]);

        return $result;
    }

    /**
     * @return list<string>
     */
    private function headings(): array
    {
        return array_map(static fn (string $column): string => __('industrial_costing.export.'.$column), self::COLUMNS);
    }

    /**
     * @param  list<array<string, mixed>>  $data
     */
    private function csv(array $data): string
    {
        $handle = fopen('php://temp', 'r+');

        if ($handle === false) {
            throw new RuntimeException('A temporary stream for the valuation could not be opened.');
        }

        fputcsv($handle, $this->headings(), ';', '"', '\\');

        foreach ($data as $row) {
            fputcsv($handle, array_map(static fn ($v) => is_string($v) ? CsvFormulaNeutralizer::neutralize($v) : $v, array_values($row)), ';', '"', '\\');
        }

        rewind($handle);

        return (string) stream_get_contents($handle);
    }

    /**
     * @param  list<array<string, mixed>>  $data
     */
    private function xlsx(array $data): string
    {
        $path = tempnam(sys_get_temp_dir(), 'wip');

        if ($path === false) {
            throw new RuntimeException('A temporary file for the valuation could not be created.');
        }

        try {
            $writer = new Writer;
            $writer->openToFile($path);
            $writer->addRow(Row::fromValues($this->headings()));

            foreach ($data as $row) {
                $writer->addRow(Row::fromValues(array_map(static fn ($v) => is_string($v) ? CsvFormulaNeutralizer::neutralize($v) : $v, array_values($row))));
            }

            $writer->close();

            return (string) file_get_contents($path);
        } finally {
            @unlink($path);
        }
    }

    /**
     * @param  list<array<string, mixed>>  $data
     */
    private function html(array $data, AccountingStandard $standard, int $year, int $month): string
    {
        $head = implode('', array_map(static fn (string $h): string => '<th>'.e($h).'</th>', $this->headings()));
        $body = '';

        foreach ($data as $row) {
            $cells = '';

            foreach ($row as $key => $value) {
                $text = $key === 'item_type' ? __('industrial_costing.enums.item_type.'.$value) : (is_float($value) ? number_format($value, 2, '.', "'") : (string) $value);
                $cells .= '<td>'.e($text).'</td>';
            }

            $body .= '<tr>'.$cells.'</tr>';
        }

        $title = __('industrial_costing.export.title_'.$standard->value, ['year' => $year, 'month' => $month]);

        return '<html><head><meta charset="utf-8"><style>body{font-family:DejaVu Sans,sans-serif;font-size:9px}table{width:100%;border-collapse:collapse}th,td{border:1px solid #999;padding:3px;text-align:right}th{background:#eee}td:first-child,td:nth-child(2){text-align:left}</style></head><body><h2>'.e($title).'</h2><table><thead><tr>'.$head.'</tr></thead><tbody>'.$body.'</tbody></table></body></html>';
    }
}
