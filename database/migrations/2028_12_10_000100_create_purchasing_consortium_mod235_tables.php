<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 235 — purchasing consortium (issue #146): a coordinating company groups the net purchase requirements of consenting member companies, buys the
 * consolidated quantity at the supplier price break and allocates the cost back to the members; plus the execution log of the "buy" decision (purchase
 * requisition drafts created from the suggested purchase quantities). Every table is owned by the coordinating company (BelongsToTenant); the members are
 * referenced by their company id and take part only after their own acceptance. Dialect-agnostic: SQLite and PostgreSQL.
 */
return new class extends Migration
{
    /**
     * @var list<string>
     */
    private const array TABLES = [
        'purchase_draft_executions', 'purchasing_consortium_allocations', 'purchasing_consortium_run_lines', 'purchasing_consortium_runs',
        'purchasing_consortium_price_breaks', 'purchasing_consortium_members', 'purchasing_consortia',
    ];

    public function up(): void
    {
        $this->consortia();
        $this->members();
        $this->priceBreaks();
        $this->runs();
        $this->runLines();
        $this->allocations();
        $this->draftExecutions();
    }

    public function down(): void
    {
        foreach (self::TABLES as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function consortia(): void
    {
        if (Schema::hasTable('purchasing_consortia')) {
            return;
        }

        Schema::create('purchasing_consortia', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('code', 40);
            $table->string('name', 160);
            $table->uuid('supplier_id')->nullable();
            $table->string('currency', 3)->default('EUR');
            $table->string('allocation_method', 16)->default('quantity');
            $table->string('status', 12)->default('ACTIVE');
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'code'], 'pcons_code_uq');
            $table->index(['tenant_id', 'status'], 'pcons_status_ix');
        });
    }

    private function members(): void
    {
        if (Schema::hasTable('purchasing_consortium_members')) {
            return;
        }

        Schema::create('purchasing_consortium_members', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('consortium_id')->constrained('purchasing_consortia')->cascadeOnDelete();
            $table->foreignUuid('member_tenant_id')->constrained('tenants')->cascadeOnDelete();
            $table->string('status', 12)->default('INVITED');
            $table->decimal('share_pct', 7, 4)->nullable();
            $table->boolean('is_coordinator')->default(false);
            $table->uuid('invited_by')->nullable();
            $table->timestamp('invited_at')->nullable();
            $table->uuid('consented_by')->nullable();
            $table->timestamp('consented_at')->nullable();
            $table->timestamp('withdrawn_at')->nullable();
            $this->audit($table);

            $table->unique(['consortium_id', 'member_tenant_id'], 'pcmem_member_uq');
            $table->index(['member_tenant_id', 'status'], 'pcmem_invitation_ix');
        });
    }

    private function priceBreaks(): void
    {
        if (Schema::hasTable('purchasing_consortium_price_breaks')) {
            return;
        }

        Schema::create('purchasing_consortium_price_breaks', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('consortium_id')->constrained('purchasing_consortia')->cascadeOnDelete();
            $table->string('item_sku', 80)->nullable();
            $table->decimal('min_quantity', 18, 4);
            $table->decimal('unit_price', 18, 4);
            $this->audit($table);

            $table->index(['consortium_id', 'item_sku', 'min_quantity'], 'pcbrk_lookup_ix');
        });
    }

    private function runs(): void
    {
        if (Schema::hasTable('purchasing_consortium_runs')) {
            return;
        }

        Schema::create('purchasing_consortium_runs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('consortium_id')->constrained('purchasing_consortia')->cascadeOnDelete();
            $table->date('run_date');
            $table->string('status', 12)->default('DRAFT');
            $table->string('allocation_method', 16);
            $table->string('currency', 3)->default('EUR');
            $table->integer('items_count')->default(0);
            $table->integer('members_count')->default(0);
            $table->decimal('total_quantity', 18, 4)->default(0);
            $table->decimal('base_amount', 16, 2)->default(0);
            $table->decimal('total_amount', 16, 2)->default(0);
            $table->decimal('savings_amount', 16, 2)->default(0);
            $table->uuid('purchase_requisition_id')->nullable();
            $table->string('purchase_requisition_number', 60)->nullable();
            $table->uuid('approved_by')->nullable();
            $table->timestamp('approved_at')->nullable();
            $table->timestamp('ordered_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'consortium_id', 'status'], 'pcrun_status_ix');
        });
    }

    private function runLines(): void
    {
        if (Schema::hasTable('purchasing_consortium_run_lines')) {
            return;
        }

        Schema::create('purchasing_consortium_run_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('run_id')->constrained('purchasing_consortium_runs')->cascadeOnDelete();
            $table->string('item_sku', 80);
            $table->string('item_name', 200)->nullable();
            $table->decimal('total_quantity', 18, 4);
            $table->decimal('base_unit_price', 18, 4)->default(0);
            $table->decimal('unit_price', 18, 4)->default(0);
            $table->decimal('price_break_min_quantity', 18, 4)->nullable();
            $table->decimal('base_amount', 16, 2)->default(0);
            $table->decimal('total_amount', 16, 2)->default(0);
            $this->audit($table);

            $table->index(['run_id', 'item_sku'], 'pcline_item_ix');
        });
    }

    private function allocations(): void
    {
        if (Schema::hasTable('purchasing_consortium_allocations')) {
            return;
        }

        Schema::create('purchasing_consortium_allocations', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('run_id')->constrained('purchasing_consortium_runs')->cascadeOnDelete();
            $table->foreignUuid('run_line_id')->constrained('purchasing_consortium_run_lines')->cascadeOnDelete();
            $table->foreignUuid('member_tenant_id')->constrained('tenants')->cascadeOnDelete();
            $table->decimal('demand_quantity', 18, 4)->default(0);
            $table->decimal('base_amount', 16, 2)->default(0);
            $table->decimal('amount', 16, 2)->default(0);
            $this->audit($table);

            $table->unique(['run_line_id', 'member_tenant_id'], 'pcalloc_line_member_uq');
            $table->index(['member_tenant_id', 'run_id'], 'pcalloc_member_ix');
        });
    }

    private function draftExecutions(): void
    {
        if (Schema::hasTable('purchase_draft_executions')) {
            return;
        }

        Schema::create('purchase_draft_executions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('safety_stock_calculation_id')->constrained('safety_stock_calculations')->cascadeOnDelete();
            $table->foreignUuid('stock_item_id')->constrained('stock_items')->cascadeOnDelete();
            $table->foreignUuid('warehouse_id')->constrained('warehouses')->cascadeOnDelete();
            $table->decimal('quantity', 18, 4);
            $table->decimal('estimated_unit_price', 18, 4)->default(0);
            $table->uuid('purchase_requisition_id');
            $table->string('purchase_requisition_number', 60)->nullable();
            $table->uuid('executed_by')->nullable();
            $this->audit($table);

            $table->unique(['safety_stock_calculation_id'], 'pdexec_calc_uq');
            $table->index(['tenant_id', 'purchase_requisition_id'], 'pdexec_req_ix');
        });
    }
};
