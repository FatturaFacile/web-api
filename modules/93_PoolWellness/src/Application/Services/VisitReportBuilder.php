<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use App\Models\User;
use Modules\PoolWellness\Http\Resources\ContactName;
use Modules\PoolWellness\Models\ServiceVisit;

/**
 * Customer visit report: water readings, Langelier status and compliance of the sample taken in the visit, the chemicals added, the tasks performed
 * and the photos. The JSON structure feeds the web preview and the printable HTML (PDF-ready) below.
 */
final class VisitReportBuilder
{
    public function __construct(private readonly PoolTexts $texts) {}

    /**
     * @return array<string, mixed>
     */
    public function build(ServiceVisit $visit): array
    {
        $installation = $visit->installation;
        $log = $visit->chemistryLog;
        $evaluation = (array) ($log?->evaluation ?? []);
        $technician = $visit->technician_id === null ? null : User::query()->whereKey($visit->technician_id)->value('name');

        return [
            'number' => $visit->number,
            'visit_type' => $visit->visit_type->value,
            'scheduled_date' => $visit->scheduled_date->toDateString(),
            'completed_at' => $visit->completed_at?->toIso8601String(),
            'installation' => [
                'name' => $installation->name,
                'address' => implode(', ', array_filter([$installation->address_line, trim($installation->postal_code.' '.$installation->municipality)])),
                'volume_cubic_meters' => (float) $installation->volume_cubic_meters,
                'standard_profile' => $installation->standard_profile->value,
            ],
            'customer_name' => ContactName::of($installation->customer),
            'technician_name' => is_string($technician) ? $technician : null,
            'readings' => $log?->readings(),
            'lsi' => $log === null || $log->lsi_value === null ? null : [
                'value' => (float) $log->lsi_value,
                'ph_saturation' => (float) $log->ph_saturation,
                'state' => $log->lsi_state?->value,
            ],
            'compliance' => $log === null ? null : ['status' => $log->compliance_status?->value, 'parameters' => (array) ($evaluation['compliance']['parameters'] ?? [])],
            'corrective_actions' => (array) ($evaluation['corrective_actions'] ?? []),
            'chemicals_added' => $visit->consumables->map(static fn ($line): array => ['description' => $line->description, 'quantity' => (float) $line->quantity, 'unit' => $line->unit])->values()->all(),
            'tasks' => array_map(static fn (array $task): array => ['code' => $task['code'], 'done' => (bool) $task['done']], $visit->checklist ?? []),
            'photos' => array_map(static fn (array $photo): array => ['kind' => $photo['kind'], 'path' => $photo['path']], $visit->photos ?? []),
            'notes' => $visit->technician_notes,
        ];
    }

    /**
     * Printable, self-contained HTML of a report (A4, print stylesheet) in the language of the request.
     *
     * @param  array<string, mixed>  $report
     */
    public function html(array $report): string
    {
        $t = fn (string $key, array $params = []): string => e($this->texts->t($key, $params));
        $rows = '';

        foreach ((array) ($report['compliance']['parameters'] ?? []) as $parameter) {
            $rows .= '<tr><td>'.$t('POOL.PARAM.'.$parameter['key']).'</td><td>'.e((string) $parameter['value']).' '.e((string) $parameter['unit']).'</td><td>'.$t('POOL.V.'.$parameter['status']).'</td></tr>';
        }

        $chemicals = '';

        foreach ((array) $report['chemicals_added'] as $line) {
            $chemicals .= '<li>'.e((string) $line['description']).' — '.e((string) $line['quantity']).' '.e((string) $line['unit']).'</li>';
        }

        $tasks = '';

        foreach ((array) $report['tasks'] as $task) {
            $tasks .= '<li>'.($task['done'] ? '&#10003; ' : '&#9633; ').$t('POOL.STEP.'.$task['code']).'</li>';
        }

        $actions = '';

        foreach ((array) $report['corrective_actions'] as $action) {
            $params = array_filter((array) $action['params'], 'is_scalar');
            $actions .= '<li>'.$t('POOL.ACTION.'.$action['code'], $params).'</li>';
        }

        $lsi = $report['lsi'] === null ? '' : '<p><strong>'.$t('POOL.REPORT.LSI').':</strong> '.e((string) $report['lsi']['value']).' — '.$t('POOL.V.'.$report['lsi']['state']).'</p>';
        $status = ($report['compliance']['status'] ?? null) === null ? '' : '<p><strong>'.$t('POOL.REPORT.COMPLIANCE').':</strong> '.$t('POOL.V.'.$report['compliance']['status']).' ('.$t('POOL.V.'.$report['installation']['standard_profile']).')</p>';

        return '<!DOCTYPE html><html lang="'.e($this->texts->locale()).'"><head><meta charset="utf-8"><title>'.$t('POOL.REPORT.TITLE').' '.e((string) $report['number']).'</title>'
            .'<style>@page{size:A4;margin:18mm}body{font-family:Arial,Helvetica,sans-serif;font-size:12px;color:#111}h1{font-size:20px}h2{font-size:14px;margin-top:18px;border-bottom:1px solid #999}table{border-collapse:collapse;width:100%}td,th{border:1px solid #bbb;padding:4px 6px;text-align:left}ul{padding-left:18px}</style></head><body>'
            .'<h1>'.$t('POOL.REPORT.TITLE').' '.e((string) $report['number']).'</h1>'
            .'<p><strong>'.e((string) $report['installation']['name']).'</strong> — '.e((string) $report['installation']['address']).' — '.e((string) $report['installation']['volume_cubic_meters']).' m³</p>'
            .'<p>'.$t('POOL.REPORT.CUSTOMER').': '.e((string) $report['customer_name']).' · '.$t('POOL.REPORT.TECHNICIAN').': '.e((string) $report['technician_name']).' · '.$t('POOL.REPORT.DATE').': '.e((string) ($report['completed_at'] ?? $report['scheduled_date'])).'</p>'
            .'<h2>'.$t('POOL.REPORT.READINGS').'</h2><table><thead><tr><th>'.$t('POOL.REPORT.PARAMETER').'</th><th>'.$t('POOL.REPORT.VALUE').'</th><th>'.$t('POOL.REPORT.STATUS').'</th></tr></thead><tbody>'.$rows.'</tbody></table>'
            .$lsi.$status
            .'<h2>'.$t('POOL.REPORT.CORRECTIVE_ACTIONS').'</h2><ul>'.$actions.'</ul>'
            .'<h2>'.$t('POOL.REPORT.CHEMICALS').'</h2><ul>'.$chemicals.'</ul>'
            .'<h2>'.$t('POOL.REPORT.TASKS').'</h2><ul>'.$tasks.'</ul>'
            .'<h2>'.$t('POOL.REPORT.NOTES').'</h2><p>'.e((string) $report['notes']).'</p>'
            .'</body></html>';
    }
}
