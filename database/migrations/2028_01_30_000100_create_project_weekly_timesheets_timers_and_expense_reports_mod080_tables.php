<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Project timesheets and expense reports (Mod 080): weekly periods that group the daily project_timesheets rows,
 * the live timer of each employee, and the project expense reports with their itemised lines.
 *
 * employee_id columns hold the id of the user (the person), like project_timesheets.user_id.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('project_timesheet_periods', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('company_id')->nullable()->index();
            $table->uuid('employee_id');
            $table->string('week_iso', 10);
            $table->date('start_date');
            $table->date('end_date');
            $table->decimal('total_logged_hours', 8, 2)->default(0);
            $table->decimal('billable_hours', 8, 2)->default(0);
            $table->decimal('non_billable_hours', 8, 2)->default(0);
            $table->string('status', 20)->default('Draft'); // Draft, Submitted, Approved, Rejected, Locked
            $table->timestamp('submitted_at')->nullable();
            $table->uuid('line_manager_id')->nullable();
            $table->uuid('line_manager_approved_by')->nullable();
            $table->timestamp('line_manager_approved_at')->nullable();
            $table->uuid('rejected_by')->nullable();
            $table->timestamp('rejected_at')->nullable();
            $table->text('rejection_reason')->nullable();
            $table->decimal('attendance_hours', 8, 2)->nullable();
            $table->decimal('attendance_delta_hours', 8, 2)->nullable();
            $table->string('attendance_status', 20)->nullable(); // Matched, UnderLogged, OverLogged, MissingAttendance
            $table->text('discrepancy_note')->nullable();
            $table->uuid('workflow_instance_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'employee_id', 'week_iso'], 'uq_ts_period_employee_week');
            $table->index(['tenant_id', 'status'], 'idx_ts_period_status');
        });

        Schema::table('project_timesheets', function (Blueprint $table): void {
            $table->uuid('timesheet_period_id')->nullable()->index();
            $table->uuid('wbs_node_id')->nullable()->index();
            $table->uuid('ticket_id')->nullable();
            $table->string('activity_type_code', 40)->nullable();
            $table->string('approval_status', 20)->default('Pending'); // project manager decision: Pending, Approved, Rejected
            $table->uuid('pm_approved_by')->nullable();
            $table->timestamp('pm_approved_at')->nullable();
            $table->text('pm_rejection_reason')->nullable();
            $table->string('billing_status', 20)->default('Unbilled'); // Unbilled, ReadyToBill, Billed, WrittenOff
            $table->uuid('sales_invoice_line_id')->nullable();
        });

        Schema::create('project_active_timers', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('company_id')->nullable()->index();
            $table->uuid('employee_id');
            $table->uuid('project_id');
            $table->uuid('wbs_node_id')->nullable();
            $table->uuid('ticket_id')->nullable();
            $table->string('activity_type_code', 40);
            $table->boolean('is_billable')->default(true);
            $table->text('description')->nullable();
            $table->timestamp('started_at');
            $table->unsignedInteger('accumulated_seconds')->default(0);
            $table->boolean('is_paused')->default(false);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'employee_id'], 'idx_active_timer_employee');
        });

        Schema::create('project_expense_reports', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('company_id')->nullable()->index();
            $table->uuid('employee_id');
            $table->date('period_start');
            $table->date('period_end');
            $table->string('title', 200);
            $table->string('currency', 3)->default('CHF');
            $table->decimal('total_amount', 14, 2)->default(0);
            $table->decimal('billable_amount', 14, 2)->default(0);
            $table->decimal('reimbursable_amount', 14, 2)->default(0);
            $table->string('status', 20)->default('Draft'); // Draft, Submitted, Approved, Rejected, Paid
            $table->timestamp('submitted_at')->nullable();
            $table->uuid('approved_by')->nullable();
            $table->timestamp('approved_at')->nullable();
            $table->uuid('rejected_by')->nullable();
            $table->timestamp('rejected_at')->nullable();
            $table->text('rejection_reason')->nullable();
            $table->timestamp('paid_at')->nullable();
            $table->uuid('workflow_instance_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'employee_id', 'status'], 'idx_expense_report_employee');
        });

        Schema::create('project_expense_items', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('expense_report_id');
            $table->date('expense_date');
            $table->uuid('project_id');
            $table->uuid('wbs_node_id')->nullable();
            $table->string('category_code', 20); // TRAVEL, MEALS, LODGING, MILEAGE, MATERIALS, OTHER
            $table->string('description', 500);
            $table->decimal('amount', 14, 2);
            $table->string('currency', 3);
            $table->decimal('exchange_rate', 14, 6)->default(1);
            $table->decimal('vat_rate', 5, 2)->default(0);
            $table->decimal('vat_amount', 14, 2)->default(0);
            $table->boolean('is_billable')->default(false);
            $table->boolean('is_reimbursable')->default(true);
            $table->decimal('mileage_km', 10, 2)->nullable();
            $table->decimal('mileage_rate', 8, 4)->nullable();
            $table->string('receipt_path', 500)->nullable();
            $table->string('receipt_original_name', 255)->nullable();
            $table->string('billing_status', 20)->default('Unbilled'); // Unbilled, ReadyToBill, Billed, WrittenOff
            $table->uuid('sales_invoice_line_id')->nullable();
            $table->uuid('project_cost_entry_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('expense_report_id')->references('id')->on('project_expense_reports')->cascadeOnDelete();
            $table->index(['tenant_id', 'project_id', 'billing_status'], 'idx_expense_item_billing');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('project_expense_items');
        Schema::dropIfExists('project_expense_reports');
        Schema::dropIfExists('project_active_timers');

        Schema::table('project_timesheets', function (Blueprint $table): void {
            $table->dropColumn(['timesheet_period_id', 'wbs_node_id', 'ticket_id', 'activity_type_code', 'approval_status', 'pm_approved_by', 'pm_approved_at', 'pm_rejection_reason', 'billing_status', 'sales_invoice_line_id']);
        });

        Schema::dropIfExists('project_timesheet_periods');
    }
};
