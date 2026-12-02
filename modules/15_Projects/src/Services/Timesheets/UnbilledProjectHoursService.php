<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use Modules\Projects\Models\Project;
use Modules\Projects\Models\ProjectCostEntry;
use Modules\Projects\Models\ProjectExpenseItem;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Queries\GetUnbilledProjectHoursQuery;
use Modules\Projects\Support\Money;

/**
 * The billing queue of Mod 081 as fed by Mod 080: approved billable hours and expense lines with billing status
 * ReadyToBill, grouped by customer, project and WBS node. Before reading it the statuses are aligned with the invoices:
 * rows that an invoice already bills move to Billed.
 */
final readonly class UnbilledProjectHoursService
{
    /**
     * @return array{groups: list<array<string, mixed>>, totals: array{hours: string, amount: string, expenses: string}}
     */
    public function handle(GetUnbilledProjectHoursQuery $query): array
    {
        $this->syncBilled();

        $timesheets = ProjectTimesheet::query()
            ->with('wbsNode')
            ->where('billing_status', 'ReadyToBill')
            ->where('is_billable', true)
            ->when($query->projectId, fn ($builder, string $projectId) => $builder->where('project_id', $projectId))
            ->when($query->upToDate, fn ($builder, string $date) => $builder->whereDate('work_date', '<=', $date))
            ->orderBy('work_date')
            ->get();
        $expenses = ProjectExpenseItem::query()
            ->where('billing_status', 'ReadyToBill')
            ->where('is_billable', true)
            ->when($query->projectId, fn ($builder, string $projectId) => $builder->where('project_id', $projectId))
            ->when($query->upToDate, fn ($builder, string $date) => $builder->whereDate('expense_date', '<=', $date))
            ->orderBy('expense_date')
            ->get();

        $projects = Project::query()->with('client')->whereIn('id', [...$timesheets->pluck('project_id')->all(), ...$expenses->pluck('project_id')->all()])->get()->keyBy('id');
        $groups = [];

        foreach ($timesheets as $entry) {
            $key = $this->group($groups, $projects->get($entry->project_id), $entry->wbs_node_id, $entry->wbsNode?->title);
            $groups[$key]['hours'] = Money::add($groups[$key]['hours'], $entry->hours_worked);
            $groups[$key]['amount'] = Money::add($groups[$key]['amount'], $entry->total_charge);
            $groups[$key]['entries'][] = [
                'type' => 'timesheet',
                'id' => (string) $entry->id,
                'employee_id' => (string) $entry->user_id,
                'date' => $entry->work_date->toDateString(),
                'hours' => (string) $entry->hours_worked,
                'rate' => (string) $entry->charge_rate,
                'amount' => (string) $entry->total_charge,
                'description' => $entry->work_summary,
            ];
        }

        foreach ($expenses as $item) {
            $key = $this->group($groups, $projects->get($item->project_id), $item->wbs_node_id, null);
            $amount = Money::amount(Money::mul($item->amount, $item->exchange_rate));
            $groups[$key]['expense_amount'] = Money::add($groups[$key]['expense_amount'], $amount);
            $groups[$key]['entries'][] = [
                'type' => 'expense',
                'id' => (string) $item->id,
                'date' => $item->expense_date->toDateString(),
                'category_code' => $item->category_code,
                'amount' => $amount,
                'description' => $item->description,
            ];
        }

        $totals = ['hours' => '0', 'amount' => '0', 'expenses' => '0'];
        $output = [];

        foreach ($groups as $group) {
            $totals['hours'] = Money::add($totals['hours'], $group['hours']);
            $totals['amount'] = Money::add($totals['amount'], $group['amount']);
            $totals['expenses'] = Money::add($totals['expenses'], $group['expense_amount']);
            $output[] = [...$group, 'hours' => Money::amount($group['hours']), 'amount' => Money::amount($group['amount']), 'expense_amount' => Money::amount($group['expense_amount'])];
        }

        return ['groups' => $output, 'totals' => ['hours' => Money::amount($totals['hours']), 'amount' => Money::amount($totals['amount']), 'expenses' => Money::amount($totals['expenses'])]];
    }

    private function clientName(?Project $project): ?string
    {
        $client = $project?->client;

        if ($client === null) {
            return null;
        }

        $name = trim((string) $client->company_name);

        return $name !== '' ? $name : trim($client->first_name.' '.$client->last_name);
    }

    /**
     * Finds or opens the group of the project and WBS node.
     *
     * @param  array<string, array<string, mixed>>  $groups
     */
    private function group(array &$groups, ?Project $project, ?string $wbsNodeId, ?string $wbsName): string
    {
        $key = ($project?->id ?? '').'|'.($wbsNodeId ?? '');
        $groups[$key] ??= [
            'client_id' => $project?->contact_id,
            'client_name' => $this->clientName($project),
            'project_id' => $project?->id,
            'project_name' => $project?->name,
            'wbs_node_id' => $wbsNodeId,
            'wbs_name' => $wbsName,
            'hours' => '0',
            'amount' => '0',
            'expense_amount' => '0',
            'entries' => [],
        ];

        return $key;
    }

    /**
     * Hours and expenses that an invoice bills move from ReadyToBill to Billed.
     */
    private function syncBilled(): void
    {
        ProjectTimesheet::query()->where('billing_status', 'ReadyToBill')->whereNotNull('invoice_id')->update(['billing_status' => 'Billed']);

        $invoiced = ProjectCostEntry::query()->where('is_invoiced', true)->whereIn('id', ProjectExpenseItem::query()->where('billing_status', 'ReadyToBill')->whereNotNull('project_cost_entry_id')->select('project_cost_entry_id'))->pluck('id');

        if ($invoiced->isNotEmpty()) {
            ProjectExpenseItem::query()->where('billing_status', 'ReadyToBill')->whereIn('project_cost_entry_id', $invoiced)->update(['billing_status' => 'Billed']);
        }
    }
}
