<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * GR/IR (fatture da ricevere) month-end closing (Mod 048): the account mapping per accounting standard (Swiss OR / Swiss
 * GAAP FER, Italian OIC), the closing runs (one per tenant and period) and their lines (goods received not invoiced per
 * purchase order line). Dialect-agnostic: runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('grir_account_mappings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index(); // null: default of the accounting standard, visible to every tenant
            $table->string('accounting_standard', 20); // swiss_or, oic
            $table->string('clearing_account_code', 20);
            $table->string('clearing_account_name', 120);
            $table->string('accrued_account_code', 20);
            $table->string('accrued_account_name', 120);
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['tenant_id', 'accounting_standard', 'is_active'], 'grir_map_tenant_standard_active');
        });

        Schema::create('grir_closing_runs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->string('period_key', 7); // YYYY-MM
            $table->date('period_end');
            $table->string('status', 20); // posted, reversed, no_accrual
            $table->string('reversal_status', 20); // pending, posted, not_required
            $table->date('reversal_date');
            $table->string('accounting_standard', 20);
            $table->string('clearing_account_code', 20);
            $table->string('accrued_account_code', 20);
            $table->string('currency', 3);
            $table->decimal('total_amount', 15, 2)->default(0);
            $table->unsignedInteger('line_count')->default(0);
            $table->uuid('journal_entry_id')->nullable();
            $table->uuid('reversal_journal_entry_id')->nullable();
            $table->timestamp('posted_at')->nullable();
            $table->timestamp('reversed_at')->nullable();
            $table->uuid('run_by')->nullable();
            $table->uuid('reversed_by')->nullable();
            $table->text('reversal_reason')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            // One closing per tenant and period: running it again returns the existing one.
            $table->unique(['tenant_id', 'period_key'], 'grir_runs_tenant_period_unique');
            $table->index(['tenant_id', 'reversal_status', 'reversal_date'], 'grir_runs_reversal_due');
        });

        Schema::create('grir_closing_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->foreignUuid('run_id')->constrained('grir_closing_runs')->cascadeOnDelete();
            $table->uuid('purchase_order_id')->index();
            $table->uuid('purchase_order_line_id');
            $table->uuid('supplier_id')->nullable();
            $table->string('currency', 3)->nullable();
            $table->decimal('exchange_rate', 14, 6)->default(1);
            $table->decimal('ordered_quantity', 15, 4)->default(0);
            $table->decimal('received_quantity', 15, 4)->default(0);
            $table->decimal('returned_quantity', 15, 4)->default(0);
            $table->decimal('invoiced_quantity', 15, 4)->default(0);
            $table->decimal('open_quantity', 15, 4)->default(0);
            $table->decimal('over_invoiced_quantity', 15, 4)->default(0);
            $table->decimal('unit_price', 15, 6)->default(0);
            $table->decimal('amount', 15, 2)->default(0); // in the currency of the order
            $table->decimal('amount_base', 15, 2)->default(0); // in the accounting currency of the tenant
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['run_id', 'purchase_order_line_id'], 'grir_lines_run_line');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('grir_closing_lines');
        Schema::dropIfExists('grir_closing_runs');
        Schema::dropIfExists('grir_account_mappings');
    }
};
