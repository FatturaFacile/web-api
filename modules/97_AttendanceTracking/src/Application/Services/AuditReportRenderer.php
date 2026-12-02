<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use App\Contracts\PdfGenerator;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;

/**
 * Renders the audit report as CSV (UTF-8 with a byte order mark for spreadsheets), JSON or PDF. The column headings and the title come from the
 * attendance_tracking language file in the active language.
 */
final class AuditReportRenderer
{
    public const array FORMATS = ['csv', 'json', 'pdf'];

    public function __construct(private readonly PdfGenerator $pdf) {}

    /**
     * @param  array{jurisdiction: string, from: string, to: string, generated_at: string, columns: list<string>, rows: list<array<string, scalar|null>>}  $report
     * @return array{content: string, filename: string, mime: string}
     *
     * @throws AttendanceException
     */
    public function render(array $report, string $format): array
    {
        $base = ($report['jurisdiction'] === 'CH' ? 'seco-arg-audit-' : 'lul-audit-').$report['from'].'_'.$report['to'];

        return match ($format) {
            'csv' => ['content' => $this->csv($report), 'filename' => $base.'.csv', 'mime' => 'text/csv; charset=UTF-8'],
            'json' => ['content' => (string) json_encode($this->json($report), JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES), 'filename' => $base.'.json', 'mime' => 'application/json'],
            'pdf' => ['content' => $this->pdf->render('attendance::audit', $this->viewData($report)), 'filename' => $base.'.pdf', 'mime' => 'application/pdf'],
            default => throw AttendanceException::because('format_invalid'),
        };
    }

    /**
     * @param  array{
     *     report: string,
     *     jurisdiction: string,
     *     month: string,
     *     from: string,
     *     to: string,
     *     generated_at: string,
     *     columns: list<string>,
     *     rows: list<array<string, scalar|null>>,
     *     matrix: list<array<string, mixed>>,
     *     totals: array<string, int>
     * }  $report
     * @return array{content: string, filename: string, mime: string}
     *
     * @throws AttendanceException
     */
    public function renderLul(array $report, string $format): array
    {
        $base = 'lul-monthly-matrix-'.$report['month'];

        return match ($format) {
            'csv' => ['content' => $this->csv($report), 'filename' => $base.'.csv', 'mime' => 'text/csv; charset=UTF-8'],
            'json' => ['content' => (string) json_encode($report, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES), 'filename' => $base.'.json', 'mime' => 'application/json'],
            'pdf' => ['content' => $this->pdf->render('attendance::lul-export', $this->viewData($report) + ['month' => $report['month'], 'totals' => $report['totals']]), 'filename' => $base.'.pdf', 'mime' => 'application/pdf'],
            default => throw AttendanceException::because('format_invalid'),
        };
    }

    /**
     * @param  array{
     *     report: string,
     *     jurisdiction: string,
     *     from: string,
     *     to: string,
     *     generated_at: string,
     *     columns: list<string>,
     *     rows: list<array<string, scalar|null>>,
     *     weekly_totals: list<array<string, scalar>>,
     *     rectification_log: list<array<string, mixed>>
     * }  $report
     * @return array{content: string, filename: string, mime: string}
     *
     * @throws AttendanceException
     */
    public function renderSeco(array $report, string $format): array
    {
        $base = 'seco-oll1-audit-'.$report['from'].'_'.$report['to'];

        return match ($format) {
            'csv' => ['content' => $this->csv($report), 'filename' => $base.'.csv', 'mime' => 'text/csv; charset=UTF-8'],
            'json' => ['content' => (string) json_encode($report, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES), 'filename' => $base.'.json', 'mime' => 'application/json'],
            'pdf' => ['content' => $this->pdf->render('attendance::seco-export', $this->viewData($report) + ['weeklyTotals' => $report['weekly_totals'], 'rectificationLog' => $report['rectification_log']]), 'filename' => $base.'.pdf', 'mime' => 'application/pdf'],
            default => throw AttendanceException::because('format_invalid'),
        };
    }

    /**
     * @param  array{jurisdiction: string, from: string, to: string, generated_at: string, columns: list<string>, rows: list<array<string, scalar|null>>}  $report
     */
    private function csv(array $report): string
    {
        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            throw AttendanceException::because('export_failed', [], 500);
        }

        fwrite($stream, "\xEF\xBB\xBF");
        fputcsv($stream, array_map(fn (string $column): string => $this->label($column), $report['columns']), ',', '"', '\\');

        foreach ($report['rows'] as $row) {
            fputcsv($stream, array_map(static fn (string $column): string => (string) ($row[$column] ?? ''), $report['columns']), ',', '"', '\\');
        }

        rewind($stream);
        $content = (string) stream_get_contents($stream);
        fclose($stream);

        return $content;
    }

    /**
     * @param  array{jurisdiction: string, from: string, to: string, generated_at: string, columns: list<string>, rows: list<array<string, scalar|null>>}  $report
     * @return array<string, mixed>
     */
    private function json(array $report): array
    {
        return [
            'report' => $report['jurisdiction'] === 'CH' ? 'seco_arg' : 'lul_dlgs66',
            'title' => $this->title($report['jurisdiction']),
            'jurisdiction' => $report['jurisdiction'],
            'from' => $report['from'],
            'to' => $report['to'],
            'generated_at' => $report['generated_at'],
            'columns' => $report['columns'],
            'rows' => $report['rows'],
        ];
    }

    /**
     * @param  array{jurisdiction: string, from: string, to: string, generated_at: string, columns: list<string>, rows: list<array<string, scalar|null>>}  $report
     * @return array<string, mixed>
     */
    private function viewData(array $report): array
    {
        return [
            'title' => $this->title($report['jurisdiction']),
            'legalBasis' => __('attendance_tracking.export.legal_basis.'.$report['jurisdiction']),
            'from' => $report['from'],
            'to' => $report['to'],
            'generatedAt' => $report['generated_at'],
            'headings' => array_map(fn (string $column): string => $this->label($column), $report['columns']),
            'columns' => $report['columns'],
            'rows' => $report['rows'],
            'labels' => [
                'period' => __('attendance_tracking.export.period'),
                'generated' => __('attendance_tracking.export.generated'),
                'rows' => __('attendance_tracking.export.rows'),
            ],
        ];
    }

    private function title(string $jurisdiction): string
    {
        return __('attendance_tracking.export.title.'.$jurisdiction);
    }

    private function label(string $column): string
    {
        return __('attendance_tracking.export.columns.'.$column);
    }
}
