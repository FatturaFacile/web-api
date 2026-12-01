<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use Illuminate\Support\Facades\DB;
use Modules\Projects\Models\Project;
use Modules\Projects\Models\ProjectExpenseItem;
use Modules\Projects\Models\ProjectWbsNode;

/**
 * The pickers of the timesheet and expense screens (Mod 080): open projects with their WBS nodes and tickets, the
 * activity types, the currencies and the expense categories. Labels are translation keys served by the API.
 */
final class TimesheetOptionsService
{
    /**
     * @return array<string, mixed>
     */
    public function handle(): array
    {
        $projects = Project::query()->with('client')->whereNotIn('status', Project::FinalStatuses)->orderBy('project_number')->get();
        $nodes = ProjectWbsNode::query()->whereIn('project_id', $projects->pluck('id'))->orderBy('wbs_code')->get(['id', 'project_id', 'wbs_code', 'title'])->groupBy('project_id');
        $tickets = DB::table('esm_tickets')
            ->whereIn('project_id', $projects->pluck('id'))
            ->whereNotIn('status', ['resolved', 'closed', 'cancelled'])
            ->get(['id', 'project_id', 'ticket_number', 'subject'])
            ->groupBy('project_id');
        $currencies = (array) config('project_timesheets.expenses.currencies', ['CHF', 'EUR']);
        $mileage = (array) config('project_timesheets.expenses.default_mileage_rate', []);

        $rows = [];

        foreach ($projects as $project) {
            $wbs = [];

            foreach ($nodes->get($project->id, []) as $node) {
                $wbs[] = ['id' => (string) $node->id, 'code' => $node->wbs_code, 'name' => $node->title];
            }

            $projectTickets = [];

            foreach ($tickets->get($project->id, []) as $ticket) {
                $projectTickets[] = ['id' => (string) $ticket->id, 'number' => $ticket->ticket_number, 'title' => $ticket->subject];
            }

            $client = $project->client;
            $rows[] = [
                'id' => (string) $project->id,
                'project_number' => $project->project_number,
                'name' => $project->name,
                'client_name' => $client === null ? null : (trim((string) $client->company_name) ?: trim($client->first_name.' '.$client->last_name)),
                'is_billable_default' => $project->billing_method !== 'fixed_price',
                'wbs_nodes' => $wbs,
                'tickets' => $projectTickets,
            ];
        }

        return [
            'projects' => $rows,
            'activity_types' => array_map(fn (string $code): array => ['code' => $code, 'label_key' => 'PROJECT_TIMESHEETS.ACTIVITY_'.$code], [...(array) config('project_timesheets.activity_types', []), WeeklyTimesheetService::DefaultActivity]),
            'currencies' => $currencies,
            'expense_categories' => array_map(fn (string $code): array => ['code' => $code, 'label_key' => 'PROJECT_TIMESHEETS.CATEGORY_'.$code, 'is_mileage' => $code === 'MILEAGE'], ProjectExpenseItem::Categories),
            'default_mileage_rate' => (string) ($mileage[$currencies[0] ?? 'CHF'] ?? '0'),
            'default_mileage_rates' => $mileage,
        ];
    }
}
