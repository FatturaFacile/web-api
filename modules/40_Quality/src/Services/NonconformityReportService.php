<?php

declare(strict_types=1);

namespace Modules\Quality\Services;

use Barryvdh\DomPDF\Facade\Pdf;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Models\QmsRcaAnalysis;

/**
 * Printable NCR summary report with the containment, the root cause analyses (including the 8D disciplines), the
 * CAPA actions with their effectiveness checks and the activity timeline. Labels follow the active locale.
 */
final class NonconformityReportService
{
    public function pdf(QmsNonconformity $nonconformity): string
    {
        return Pdf::loadHTML($this->html($nonconformity))->setPaper('a4')->output();
    }

    public function html(QmsNonconformity $nonconformity): string
    {
        $nonconformity->loadMissing(['capaActions', 'rcaAnalyses', 'events', 'evidence']);

        $sections = [
            $this->summary($nonconformity),
            $this->containment($nonconformity),
            $this->analyses($nonconformity),
            $this->actions($nonconformity),
            $this->evidence($nonconformity),
            $this->timeline($nonconformity),
        ];

        $style = 'body{font-family:DejaVu Sans,sans-serif;font-size:10px;color:#1f2937}h1{font-size:18px;margin:0 0 4px}h2{font-size:12px;margin:14px 0 4px;border-bottom:1px solid #9ca3af}table{width:100%;border-collapse:collapse}td,th{border:1px solid #d1d5db;padding:3px 5px;text-align:left;vertical-align:top}th{background:#f3f4f6}.muted{color:#6b7280}';

        return '<html><head><meta charset="utf-8"><style>'.$style.'</style></head><body>'.implode('', $sections).'</body></html>';
    }

    private function summary(QmsNonconformity $nc): string
    {
        $rows = [
            'number' => $nc->number,
            'source' => $this->enum('source', $nc->source),
            'severity' => $this->enum('severity', $nc->severity),
            'priority' => $this->enum('priority', $nc->priority),
            'status' => $this->enum('status', $nc->status),
            'detected_at' => $nc->detected_at->toDateString(),
            'due_date' => $nc->due_date?->toDateString(),
            'department' => $nc->department,
            'lot_number' => $nc->lot_number,
            'affected_quantity' => $nc->affected_quantity,
            'non_quality_cost' => $nc->non_quality_cost !== null ? $nc->non_quality_cost.' '.($nc->cost_currency ?? '') : null,
        ];

        return '<h1>'.$this->e($nc->number.' — '.$nc->title).'</h1><p class="muted">'.$this->e((string) $nc->description).'</p>'
            .$this->keyValueTable($rows);
    }

    private function containment(QmsNonconformity $nc): string
    {
        return '<h2>'.$this->label('containment').'</h2>'.$this->keyValueTable([
            'containment_type' => $nc->containment_type !== null ? $this->enum('containment', $nc->containment_type) : null,
            'blocked_quantity' => $nc->blocked_quantity,
            'containment_action' => $nc->containment_action,
            'containment_completed_at' => $nc->containment_completed_at?->toDateString(),
            'root_cause' => $nc->root_cause,
        ]);
    }

    private function analyses(QmsNonconformity $nc): string
    {
        $html = '<h2>'.$this->label('analyses').'</h2>';
        if ($nc->rcaAnalyses->isEmpty()) {
            return $html.'<p class="muted">'.$this->label('none').'</p>';
        }

        foreach ($nc->rcaAnalyses as $analysis) {
            $html .= '<p><strong>'.$this->e($this->enum('method', $analysis->method)).'</strong> — '.$this->e($analysis->problem_statement).'</p>';
            $html .= $this->analysisBody($analysis);
            if (filled($analysis->root_cause)) {
                $html .= '<p><em>'.$this->label('root_cause').':</em> '.$this->e((string) $analysis->root_cause).'</p>';
            }
        }

        return $html;
    }

    private function analysisBody(QmsRcaAnalysis $analysis): string
    {
        /** @var array<string, mixed> $content */
        $content = $analysis->content;

        return match ($analysis->method) {
            QmsRcaAnalysis::FiveWhys => '<ol>'.implode('', array_map(
                fn (array $why): string => '<li>'.$this->e((string) ($why['question'] ?? '')).' '.$this->e((string) ($why['answer'] ?? '')).'</li>',
                (array) ($content['whys'] ?? []),
            )).'</ol>',
            QmsRcaAnalysis::Ishikawa => '<table>'.implode('', array_map(
                fn (string $category): string => '<tr><th>'.$this->e($this->enum('category', $category)).'</th><td>'.$this->e(implode('; ', array_map(
                    static fn (array $cause): string => $cause['text'].($cause['sub_causes'] !== [] ? ' ('.implode(', ', $cause['sub_causes']).')' : ''),
                    (array) ($content['categories'][$category] ?? []),
                ))).'</td></tr>',
                QmsRcaAnalysis::IshikawaCategories,
            )).'</table>',
            QmsRcaAnalysis::EightD => '<table>'.implode('', array_map(
                fn (string $d): string => '<tr><th>'.strtoupper($d).'</th><td>'.$this->e($this->flatten((array) ($content[$d] ?? []))).'</td></tr>',
                QmsRcaAnalysis::Disciplines,
            )).'</table>',
            default => '',
        };
    }

    private function actions(QmsNonconformity $nc): string
    {
        $html = '<h2>'.$this->label('actions').'</h2>';
        if ($nc->capaActions->isEmpty()) {
            return $html.'<p class="muted">'.$this->label('none').'</p>';
        }

        $rows = $nc->capaActions->map(fn (QmsCapaAction $action): string => '<tr><td>'.$this->e($action->number).'</td><td>'.$this->e($this->enum('capa_type', $action->type)).'</td><td>'.$this->e($action->title).'</td><td>'.$action->due_date->toDateString().'</td><td>'.$this->e($this->enum('capa_status', $action->status)).'</td><td>'.($action->effectiveness_check_due_date?->toDateString() ?? '').'</td><td>'.$this->e((string) $action->effectiveness_result).'</td></tr>')->implode('');

        return $html.'<table><tr><th>#</th><th>'.$this->label('type').'</th><th>'.$this->label('title').'</th><th>'.$this->label('due').'</th><th>'.$this->label('status').'</th><th>'.$this->label('check_due').'</th><th>'.$this->label('result').'</th></tr>'.$rows.'</table>';
    }

    private function evidence(QmsNonconformity $nc): string
    {
        if ($nc->evidence->isEmpty()) {
            return '';
        }

        return '<h2>'.$this->label('evidence').'</h2><ul>'.$nc->evidence->map(fn ($file): string => '<li>'.$this->e($file->original_name.($file->caption !== null ? ' — '.$file->caption : '')).'</li>')->implode('').'</ul>';
    }

    private function timeline(QmsNonconformity $nc): string
    {
        $rows = $nc->events->sortBy('seq')->map(fn ($event): string => '<tr><td>'.$event->created_at?->format('Y-m-d H:i').'</td><td>'.$this->e($this->enum('event', $event->event)).'</td><td>'.$this->e(trim(($event->from_status ?? '').' → '.($event->to_status ?? ''), ' →')).'</td></tr>')->implode('');

        return '<h2>'.$this->label('timeline').'</h2><table>'.$rows.'</table>';
    }

    /**
     * @param  array<string, mixed>  $rows
     */
    private function keyValueTable(array $rows): string
    {
        $html = '';
        foreach ($rows as $key => $value) {
            if ($value === null || $value === '') {
                continue;
            }
            $html .= '<tr><th style="width:30%">'.$this->label($key).'</th><td>'.$this->e((string) $value).'</td></tr>';
        }

        return '<table>'.$html.'</table>';
    }

    /**
     * @param  array<mixed>  $data
     */
    private function flatten(array $data): string
    {
        $parts = [];
        array_walk_recursive($data, static function (mixed $value, string|int $key) use (&$parts): void {
            if (is_scalar($value) && $value !== '') {
                $parts[] = (is_string($key) ? $key.': ' : '').(is_bool($value) ? ($value ? 'yes' : 'no') : (string) $value);
            }
        });

        return implode('; ', $parts);
    }

    private function label(string $key): string
    {
        return (string) __('quality_ncr.report.'.$key);
    }

    private function enum(string $group, string $value): string
    {
        $key = "quality_ncr.enums.{$group}.{$value}";
        $translated = __($key);

        return $translated === $key ? $value : (string) $translated;
    }

    private function e(string $value): string
    {
        return htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
    }
}
