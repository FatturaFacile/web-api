<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Enterprise\EventBus\Services\EventDispatcher;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Projects\Commands\ApproveExpenseReportCommand;
use Modules\Projects\Commands\RejectExpenseReportCommand;
use Modules\Projects\Commands\SubmitExpenseReportCommand;
use Modules\Projects\Commands\UploadExpenseReceiptCommand;
use Modules\Projects\Commands\UpsertExpenseReportCommand;
use Modules\Projects\Contracts\JobCostingAccumulationServiceInterface;
use Modules\Projects\Contracts\ProjectFxRateResolverInterface;
use Modules\Projects\DTOs\RecordJobCostDTO;
use Modules\Projects\Events\ExpenseReportApprovedEvent;
use Modules\Projects\Events\ProjectBillableHoursReadyEvent;
use Modules\Projects\Events\ProjectExpenseApprovedEvent;
use Modules\Projects\Events\ProjectExpensePostingReadyEvent;
use Modules\Projects\Models\Project;
use Modules\Projects\Models\ProjectExpenseItem;
use Modules\Projects\Models\ProjectExpenseReport;
use Modules\Projects\Models\ProjectWbsNode;
use Modules\Projects\Services\ProjectApprovalRouter;
use Modules\Projects\Services\ProjectExpenseService;
use Modules\Projects\Support\Money;
use Modules\Projects\Support\ProjectAuditTrail;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;

/**
 * Project expense reports (Mod 080): itemised lines in CHF or EUR with VAT, mileage priced as kilometres times rate, and a
 * receipt per line. Approval books every line on its project (job costing, Mod 082), puts the billable lines in the
 * billing queue (Mod 081) and releases the reimbursable amount for payment.
 *
 * Amounts of a line are gross, in the currency of the line; the exchange rate converts them to the currency of the report.
 */
final readonly class ProjectExpenseReportService
{
    public function __construct(
        private JobCostingAccumulationServiceInterface $costing,
        private ProjectFxRateResolverInterface $fx,
        private EventDispatcher $dispatcher,
        private ProjectAuditTrail $audit,
        private ProjectApprovalRouter $approvals,
        private TenantContext $tenantContext,
    ) {}

    /**
     * @throws ValidationException when a line does not fit
     * @throws ConflictHttpException when the report can no longer be changed
     */
    public function upsert(UpsertExpenseReportCommand $command): ProjectExpenseReport
    {
        $currencies = (array) config('project_timesheets.expenses.currencies', ['CHF', 'EUR']);

        if (! in_array($command->currency, $currencies, true)) {
            throw ValidationException::withMessages(['currency' => __('projects_errors.expense_report.currency_unsupported', ['currency' => $command->currency])]);
        }

        if ($command->periodEnd < $command->periodStart) {
            throw ValidationException::withMessages(['period_end' => __('projects_errors.expense_report.period_order')]);
        }

        return DB::transaction(function () use ($command): ProjectExpenseReport {
            if ($command->reportId !== null) {
                $report = ProjectExpenseReport::query()->whereKey($command->reportId)->lockForUpdate()->firstOrFail();
                $this->assertEditable($report);
                $report->forceFill(['title' => $command->title, 'period_start' => $command->periodStart, 'period_end' => $command->periodEnd, 'currency' => $command->currency])->save();
            } else {
                $tenantId = (string) $this->tenantContext->getTenantId();
                $report = ProjectExpenseReport::create([
                    'tenant_id' => $tenantId,
                    'company_id' => $tenantId,
                    'employee_id' => $command->employeeId,
                    'title' => $command->title,
                    'period_start' => $command->periodStart,
                    'period_end' => $command->periodEnd,
                    'currency' => $command->currency,
                    'status' => ProjectExpenseReport::Draft,
                ]);
            }

            $existing = $report->items()->get()->keyBy('id');
            $kept = [];

            foreach ($command->items as $index => $line) {
                $kept[] = $this->saveItem($report, $line, $index, $existing->get($line['id'] ?? ''))->id;
            }

            foreach ($existing as $item) {
                if (! in_array($item->id, $kept, true)) {
                    $this->deleteReceipt($item);
                    $item->delete();
                }
            }

            return $this->recalculate($report);
        });
    }

    public function uploadReceipt(UploadExpenseReceiptCommand $command): ProjectExpenseItem
    {
        return DB::transaction(function () use ($command): ProjectExpenseItem {
            $report = ProjectExpenseReport::query()->whereKey($command->reportId)->lockForUpdate()->firstOrFail();
            $this->assertEditable($report);
            $item = ProjectExpenseItem::query()->where('expense_report_id', $report->id)->whereKey($command->itemId)->firstOrFail();

            $this->deleteReceipt($item);
            $directory = trim((string) config('project_timesheets.expenses.receipt_directory'), '/').'/'.$report->tenant_id.'/'.$report->id;
            $extension = strtolower($command->file->getClientOriginalExtension() ?: $command->file->extension() ?: 'bin');
            $path = $command->file->storeAs($directory, Str::uuid7().'.'.$extension, (string) config('project_timesheets.expenses.receipt_disk', 'local'));

            $item->forceFill(['receipt_path' => $path, 'receipt_original_name' => mb_substr($command->file->getClientOriginalName(), 0, 255)])->save();

            return $item;
        });
    }

    public function submit(SubmitExpenseReportCommand $command): ProjectExpenseReport
    {
        return DB::transaction(function () use ($command): ProjectExpenseReport {
            $report = ProjectExpenseReport::query()->whereKey($command->reportId)->lockForUpdate()->firstOrFail();
            $this->assertEditable($report);

            if (! $report->items()->exists()) {
                throw ValidationException::withMessages(['items' => __('projects_errors.expense_report.no_items')]);
            }

            $report->forceFill(['status' => ProjectExpenseReport::Submitted, 'submitted_at' => now(), 'rejected_by' => null, 'rejected_at' => null, 'rejection_reason' => null])->save();
            $companyId = (string) ($report->company_id ?? $report->tenant_id);

            $this->approvals->routeIfConfigured(
                (string) config('project_timesheets.workflows.expense_report'),
                $report,
                ['report_id' => $report->id, 'employee_id' => $report->employee_id, 'currency' => $report->currency, 'total_amount' => $report->total_amount],
                (string) $report->tenant_id,
                $companyId,
                $command->actorId
            );

            return $report;
        });
    }

    public function approve(ApproveExpenseReportCommand $command): ProjectExpenseReport
    {
        return DB::transaction(function () use ($command): ProjectExpenseReport {
            $report = ProjectExpenseReport::query()->whereKey($command->reportId)->lockForUpdate()->firstOrFail();

            if ($report->status !== ProjectExpenseReport::Submitted) {
                throw new ConflictHttpException(__('projects_errors.expense_report.approve_only_submitted', ['status' => $report->status]));
            }

            $companyId = (string) ($report->company_id ?? $report->tenant_id);
            $ready = [];

            foreach ($report->items()->lockForUpdate()->get() as $item) {
                $project = Project::query()->whereKey($item->project_id)->firstOrFail();

                if (! $project->isOpen()) {
                    throw new ConflictHttpException(__('projects_errors.timesheet.project_closed', ['number' => $project->project_number, 'status' => $project->status]));
                }

                $this->book($report, $item, $project, $command->approverId, $companyId);

                if ($item->is_billable) {
                    $item->forceFill(['billing_status' => 'ReadyToBill'])->save();
                    $ready[(string) $project->id] = Money::add($ready[(string) $project->id] ?? '0', Money::mul($item->amount, $item->exchange_rate));
                }
            }

            $report->forceFill(['status' => ProjectExpenseReport::Approved, 'approved_by' => $command->approverId, 'approved_at' => now()])->save();

            foreach ($ready as $projectId => $amount) {
                $this->dispatcher->publishAndDispatch(new ProjectBillableHoursReadyEvent($projectId, 'expense', (string) $report->id, '0.00', Money::amount($amount), (string) $report->tenant_id, $companyId));
            }

            $this->dispatcher->publishAndDispatch(new ExpenseReportApprovedEvent(
                reportId: (string) $report->id,
                employeeId: (string) $report->employee_id,
                currency: $report->currency,
                totalAmount: (string) $report->total_amount,
                billableAmount: (string) $report->billable_amount,
                reimbursableAmount: (string) $report->reimbursable_amount,
                approverId: $command->approverId,
                tenantId: (string) $report->tenant_id,
                companyId: $companyId,
            ));

            return $report;
        });
    }

    public function reject(RejectExpenseReportCommand $command): ProjectExpenseReport
    {
        return DB::transaction(function () use ($command): ProjectExpenseReport {
            $report = ProjectExpenseReport::query()->whereKey($command->reportId)->lockForUpdate()->firstOrFail();

            if ($report->status !== ProjectExpenseReport::Submitted) {
                throw new ConflictHttpException(__('projects_errors.expense_report.reject_only_submitted', ['status' => $report->status]));
            }

            $report->forceFill(['status' => ProjectExpenseReport::Rejected, 'rejected_by' => $command->actorId, 'rejected_at' => now(), 'rejection_reason' => $command->reason])->save();

            return $report;
        });
    }

    /**
     * Records that the reimbursable amount was paid to the employee.
     */
    public function markPaid(ProjectExpenseReport $report): ProjectExpenseReport
    {
        return DB::transaction(function () use ($report): ProjectExpenseReport {
            $locked = ProjectExpenseReport::query()->whereKey($report->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== ProjectExpenseReport::Approved) {
                throw new ConflictHttpException(__('projects_errors.expense_report.paid_only_approved', ['status' => $locked->status]));
            }

            $locked->forceFill(['status' => ProjectExpenseReport::Paid, 'paid_at' => now()])->save();

            return $locked;
        });
    }

    public function delete(ProjectExpenseReport $report): void
    {
        DB::transaction(function () use ($report): void {
            $locked = ProjectExpenseReport::query()->whereKey($report->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== ProjectExpenseReport::Draft) {
                throw new ConflictHttpException(__('projects_errors.expense_report.delete_only_draft', ['status' => $locked->status]));
            }

            foreach ($locked->items()->get() as $item) {
                $this->deleteReceipt($item);
                $item->delete();
            }

            $locked->delete();
        });
    }

    /**
     * The receipt file of a line, for download.
     *
     * @return array{disk: string, path: string, name: string}|null
     */
    public function receiptOf(ProjectExpenseItem $item): ?array
    {
        $disk = (string) config('project_timesheets.expenses.receipt_disk', 'local');

        if ($item->receipt_path === null || ! Storage::disk($disk)->exists($item->receipt_path)) {
            return null;
        }

        return ['disk' => $disk, 'path' => $item->receipt_path, 'name' => $item->receipt_original_name ?? basename($item->receipt_path)];
    }

    /**
     * Recomputes the totals of the report, in its currency, from the lines.
     */
    public function recalculate(ProjectExpenseReport $report): ProjectExpenseReport
    {
        $total = '0';
        $billable = '0';
        $reimbursable = '0';

        foreach ($report->items()->get() as $item) {
            $line = Money::mul($item->amount, $item->exchange_rate);
            $total = Money::add($total, $line);
            $billable = $item->is_billable ? Money::add($billable, $line) : $billable;
            $reimbursable = $item->is_reimbursable ? Money::add($reimbursable, $line) : $reimbursable;
        }

        $report->forceFill(['total_amount' => Money::amount($total), 'billable_amount' => Money::amount($billable), 'reimbursable_amount' => Money::amount($reimbursable)])->save();

        return $report;
    }

    /**
     * @param  array<string, mixed>  $line
     */
    private function saveItem(ProjectExpenseReport $report, array $line, int $index, ?ProjectExpenseItem $current): ProjectExpenseItem
    {
        $project = Project::query()->whereKey($line['project_id'])->first();

        if (! $project instanceof Project || ! $project->isOpen()) {
            throw ValidationException::withMessages(["items.{$index}.project_id" => __('projects_errors.weekly.unknown_project')]);
        }

        $wbsNodeId = $line['wbs_node_id'] ?? null;

        if ($wbsNodeId !== null && ! ProjectWbsNode::query()->whereKey($wbsNodeId)->where('project_id', $project->id)->exists()) {
            throw ValidationException::withMessages(["items.{$index}.wbs_node_id" => __('projects_errors.wbs.node_not_in_project')]);
        }

        $category = (string) $line['category_code'];
        $currency = (string) ($line['currency'] ?? $report->currency);
        $rate = Money::of($line['exchange_rate'] ?? '1');
        $mileageKm = null;
        $mileageRate = null;

        if ($category === 'MILEAGE') {
            $mileageKm = Money::of($line['mileage_km'] ?? null);
            $mileageRate = Money::of($line['mileage_rate'] ?? config("project_timesheets.expenses.default_mileage_rate.{$currency}", '0'));

            if (! Money::isPositive($mileageKm) || ! Money::isPositive($mileageRate)) {
                throw ValidationException::withMessages(["items.{$index}.mileage_km" => __('projects_errors.expense_report.mileage_needs_km_rate')]);
            }

            $amount = Money::amount(Money::mul($mileageKm, $mileageRate));
        } else {
            $amount = Money::amount($line['amount'] ?? null);
        }

        if (! Money::isPositive($amount) || ! Money::isPositive($rate)) {
            throw ValidationException::withMessages(["items.{$index}.amount" => __('projects_errors.expense_report.amount_positive')]);
        }

        $vatRate = Money::of($line['vat_rate'] ?? '0');
        $vatAmount = Money::isPositive($vatRate) ? Money::amount(Money::sub($amount, Money::div($amount, Money::add('1', Money::div($vatRate, '100') ?? '0')) ?? $amount)) : '0.00';

        $values = [
            'tenant_id' => $report->tenant_id,
            'expense_report_id' => $report->id,
            'expense_date' => $line['expense_date'],
            'project_id' => $project->id,
            'wbs_node_id' => $wbsNodeId,
            'category_code' => $category,
            'description' => (string) $line['description'],
            'amount' => $amount,
            'currency' => $currency,
            'exchange_rate' => $rate,
            'vat_rate' => Money::amount($vatRate),
            'vat_amount' => $vatAmount,
            'is_billable' => (bool) ($line['is_billable'] ?? false),
            'is_reimbursable' => (bool) ($line['is_reimbursable'] ?? true),
            'mileage_km' => $mileageKm !== null ? Money::amount($mileageKm) : null,
            'mileage_rate' => $mileageRate,
        ];

        if ($current instanceof ProjectExpenseItem) {
            $current->forceFill($values)->save();

            return $current;
        }

        return ProjectExpenseItem::create($values + ['billing_status' => 'Unbilled']);
    }

    /**
     * Books the line on its project and announces it to the ledger.
     */
    private function book(ProjectExpenseReport $report, ProjectExpenseItem $item, Project $project, string $approverId, string $companyId): void
    {
        $inReportCurrency = Money::amount(Money::mul($item->amount, $item->exchange_rate));
        $base = $this->toBaseCurrency($report, $inReportCurrency, $item->expense_date->toDateString());

        $entry = $this->costing->recordCost(new RecordJobCostDTO(
            projectId: (string) $project->id,
            costCategory: 'expense',
            costSourceType: 'project_expense_item',
            costSourceId: (string) $item->id,
            quantity: '1',
            unitCost: $base,
            totalCost: $base,
            incurredDate: $item->expense_date->toDateString(),
            taskId: null,
            uom: 'PCE',
            isBillable: (bool) $item->is_billable,
            userId: $approverId,
            companyId: $companyId,
            description: "[{$item->category_code}] {$item->description}",
        ));
        $item->forceFill(['project_cost_entry_id' => $entry->id])->save();

        $this->audit->record($project, $approverId, 'expense_report_item_approved', "Approved expense {$item->category_code} of {$base}", [], ['report_id' => $report->id, 'cost_entry_id' => $entry->id], $item);

        $this->dispatcher->publishAndDispatch(new ProjectExpenseApprovedEvent(
            costEntryId: (string) $entry->id,
            projectId: (string) $project->id,
            expenseCategory: 'expense',
            totalCost: (float) $base,
            isBillable: (bool) $item->is_billable,
            incurredDate: $item->expense_date->toDateString(),
            tenantId: (string) $project->tenant_id,
            companyId: $companyId,
        ));

        if ($item->is_reimbursable) {
            $this->dispatcher->publishAndDispatch(new ProjectExpensePostingReadyEvent(
                costEntryId: (string) $entry->id,
                projectId: (string) $project->id,
                expenseCategory: 'expense',
                amount: $base,
                debitAccountCode: ProjectExpenseService::ExpenseAccountCode,
                creditAccountCode: ProjectExpenseService::ReimbursementPayableAccountCode,
                incurredDate: $item->expense_date->toDateString(),
                tenantId: (string) $project->tenant_id,
                companyId: $companyId,
            ));
        }
    }

    /**
     * Converts an amount of the report currency to the accounting currency of the company, at the rate of the day.
     */
    private function toBaseCurrency(ProjectExpenseReport $report, string $amount, string $date): string
    {
        $rate = $this->fx->rateOn((string) $report->tenant_id, $report->currency, $date);

        if ($rate === null) {
            $base = Tenant::query()->whereKey($report->tenant_id)->value('default_currency');

            if ($base !== $report->currency) {
                throw ValidationException::withMessages(['currency' => __('projects_errors.expense_report.fx_rate_missing', ['currency' => $report->currency, 'date' => $date])]);
            }

            return $amount;
        }

        return Money::amount(Money::mul($amount, $rate));
    }

    private function assertEditable(ProjectExpenseReport $report): void
    {
        if (! $report->isEditable()) {
            throw new ConflictHttpException(__('projects_errors.expense_report.locked', ['status' => $report->status]));
        }
    }

    private function deleteReceipt(ProjectExpenseItem $item): void
    {
        if ($item->receipt_path !== null) {
            Storage::disk((string) config('project_timesheets.expenses.receipt_disk', 'local'))->delete($item->receipt_path);
            $item->forceFill(['receipt_path' => null, 'receipt_original_name' => null])->save();
        }
    }
}
