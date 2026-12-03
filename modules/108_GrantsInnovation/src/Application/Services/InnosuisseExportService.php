<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Models\InnovationProject;
use Modules\GrantsInnovation\Models\Milestone;
use Modules\GrantsInnovation\Models\PartnerPayment;
use Modules\GrantsInnovation\Models\RdInnosuisseTimesheet;

/**
 * Cost statement of an Innosuisse project for the final report on the Innolink portal: the personnel lines (only the timesheets signed by the researcher
 * and the manager and still intact count, never a draft), the totals by role category and by month, the milestones and the cash paid to the academic
 * partners. Delivered as structured data or as a semicolon separated file (UTF-8 with BOM) that opens in Excel.
 */
final class InnosuisseExportService
{
    /** @var list<string> */
    private const array CSV_HEADER = [
        'section', 'reference', 'year', 'month', 'employee_id', 'role_category', 'contribution_type', 'hours', 'actual_hourly_cost', 'hourly_cap',
        'applied_hourly_rate', 'amount', 'status', 'researcher_signature', 'manager_signature',
    ];

    public function __construct(private readonly ProjectService $projects, private readonly TimesheetService $timesheets) {}

    /**
     * @return array<string, mixed>
     *
     * @throws GrantsDomainException project_not_found, export_not_innosuisse
     */
    public function statement(string $projectId): array
    {
        $project = $this->projects->find($projectId);

        if ($project->project_type->value !== 'Innosuisse_CH') {
            throw GrantsDomainException::because('export_not_innosuisse', ['type' => $project->project_type->value]);
        }

        $sheets = RdInnosuisseTimesheet::query()->where('project_id', $project->id)->orderBy('period_year')->orderBy('period_month')->orderBy('employee_id')->get();
        $counted = $sheets->filter(fn (RdInnosuisseTimesheet $sheet): bool => $sheet->status->isLocked() && $this->timesheets->signaturesValid($sheet));
        $excluded = $sheets->count() - $counted->count();

        $personnel = $counted->map(static fn (RdInnosuisseTimesheet $sheet): array => [
            'timesheet_id' => (string) $sheet->id,
            'year' => (int) $sheet->period_year,
            'month' => (int) $sheet->period_month,
            'employee_id' => (string) $sheet->employee_id,
            'role_category' => $sheet->role_category,
            'contribution_type' => $sheet->contribution_type->value,
            'hours' => round((float) $sheet->hours_logged, 2),
            'actual_hourly_cost' => round((float) $sheet->actual_hourly_employer_cost, 4),
            'hourly_cap' => $sheet->innosuisse_max_hourly_cap === null ? null : round((float) $sheet->innosuisse_max_hourly_cap, 2),
            'applied_hourly_rate' => round((float) $sheet->applied_hourly_rate, 4),
            'eligible_cost' => round((float) $sheet->total_eligible_cost, 2),
            'status' => $sheet->status->value,
            'researcher_signature' => $sheet->researcher_signature_hash,
            'manager_signature' => $sheet->pm_signature_hash,
        ])->values()->all();

        $payments = PartnerPayment::query()->where('project_id', $project->id)->orderBy('paid_at')->get();
        $milestones = Milestone::query()->where('project_id', $project->id)->orderBy('due_date')->get();
        $cashPaid = round((float) $payments->sum('amount'), 2);

        return [
            'project' => [
                'id' => (string) $project->id,
                'code' => $project->code,
                'title' => $project->title,
                'portal_reference' => $project->external_portal_ref,
                'currency' => $project->currency,
                'start_date' => $project->start_date?->toDateString(),
                'end_date' => $project->end_date?->toDateString(),
                'approved_budget' => (float) $project->total_approved_budget,
                'approved_grant' => (float) $project->approved_grant_amount,
            ],
            'personnel' => $personnel,
            'totals' => [
                'hours' => round((float) array_sum(array_column($personnel, 'hours')), 2),
                'eligible_personnel_cost' => round((float) array_sum(array_column($personnel, 'eligible_cost')), 2),
                'cash_paid_to_partners' => $cashPaid,
                'total_eligible_cost' => round((float) array_sum(array_column($personnel, 'eligible_cost')) + $cashPaid, 2),
                'by_role_category' => $this->group($personnel, 'role_category'),
                'by_month' => $this->group($personnel, null),
            ],
            'milestones' => $milestones->map(static fn (Milestone $milestone): array => [
                'code' => $milestone->code,
                'title' => $milestone->title,
                'due_date' => $milestone->due_date?->toDateString(),
                'cash_budget' => (float) $milestone->cash_budget,
                'in_kind_budget' => (float) $milestone->in_kind_budget,
                'status' => $milestone->status,
            ])->values()->all(),
            'partner_payments' => $payments->map(static fn (PartnerPayment $payment): array => [
                'partner_code' => $payment->partner_code,
                'invoice_ref' => $payment->invoice_ref,
                'amount' => (float) $payment->amount,
                'paid_at' => $payment->paid_at?->toDateString(),
            ])->values()->all(),
            'excluded_timesheets' => $excluded,
        ];
    }

    /**
     * @return array{filename: string, content: string}
     */
    public function csv(string $projectId): array
    {
        $statement = $this->statement($projectId);
        $project = $statement['project'];
        $rows = [self::CSV_HEADER];

        foreach ($statement['personnel'] as $line) {
            $rows[] = ['personnel', $line['timesheet_id'], $line['year'], $line['month'], $line['employee_id'], $line['role_category'], $line['contribution_type'], $line['hours'],
                $line['actual_hourly_cost'], $line['hourly_cap'], $line['applied_hourly_rate'], $line['eligible_cost'], $line['status'], $line['researcher_signature'], $line['manager_signature']];
        }

        foreach ($statement['partner_payments'] as $payment) {
            $rows[] = ['partner_payment', $payment['invoice_ref'] ?? $payment['partner_code'], null, null, null, null, null, null, null, null, null, $payment['amount'], $payment['paid_at'], null, null];
        }

        $rows[] = ['total_personnel', $project['code'], null, null, null, null, null, $statement['totals']['hours'], null, null, null, $statement['totals']['eligible_personnel_cost'], null, null, null];
        $rows[] = ['total_eligible', $project['code'], null, null, null, null, null, null, null, null, null, $statement['totals']['total_eligible_cost'], $project['currency'], null, null];

        $handle = fopen('php://temp', 'r+');

        foreach ($rows as $row) {
            fputcsv($handle, array_map(static fn (mixed $cell): string => $cell === null ? '' : (string) $cell, $row), ';', '"', '\\');
        }

        rewind($handle);
        $content = "\u{FEFF}".(string) stream_get_contents($handle);
        fclose($handle);

        return ['filename' => 'innosuisse-'.preg_replace('/[^A-Za-z0-9_-]+/', '-', (string) $project['code']).'.csv', 'content' => $content];
    }

    /**
     * @param  list<array<string, mixed>>  $personnel
     * @return list<array<string, mixed>>
     */
    private function group(array $personnel, ?string $key): array
    {
        $groups = [];

        foreach ($personnel as $line) {
            $label = $key === null ? sprintf('%04d-%02d', $line['year'], $line['month']) : (string) ($line[$key] ?? '');
            $groups[$label] ??= ['key' => $label, 'hours' => 0.0, 'eligible_cost' => 0.0];
            $groups[$label]['hours'] = round($groups[$label]['hours'] + (float) $line['hours'], 2);
            $groups[$label]['eligible_cost'] = round($groups[$label]['eligible_cost'] + (float) $line['eligible_cost'], 2);
        }

        ksort($groups);

        return array_values($groups);
    }
}
