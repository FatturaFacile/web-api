<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Issue #201 — non-conformity workspace: richer NCR record (links, containment, cost of non-quality), evidence files,
     * activity timeline, structured root cause analyses (5 Whys, Ishikawa, 8D) and CAPA verification planning.
     * Related records stay referenced by id (checked by the application); new tables only plus nullable columns.
     */
    public function up(): void
    {
        Schema::table('qms_nonconformities', function (Blueprint $table): void {
            $table->string('priority', 10)->default('medium');
            $table->string('department', 120)->nullable();
            $table->date('due_date')->nullable();
            $table->uuid('product_id')->nullable();
            $table->uuid('stock_lot_id')->nullable();
            $table->string('lot_number', 80)->nullable();
            $table->uuid('purchase_order_id')->nullable();
            $table->uuid('sales_order_id')->nullable();
            $table->uuid('production_order_id')->nullable();
            $table->uuid('inspection_plan_id')->nullable();
            $table->decimal('affected_quantity', 14, 3)->nullable();
            $table->decimal('blocked_quantity', 14, 3)->nullable();
            $table->string('containment_type', 30)->nullable();
            $table->timestamp('containment_completed_at')->nullable();
            $table->decimal('non_quality_cost', 14, 2)->nullable();
            $table->string('cost_currency', 3)->nullable();

            $table->index(['tenant_id', 'due_date']);
        });

        Schema::table('qms_capa_actions', function (Blueprint $table): void {
            $table->uuid('root_cause_analysis_id')->nullable();
            $table->uuid('follow_up_of_id')->nullable();
            $table->text('implementation_notes')->nullable();
            $table->text('verification_criteria')->nullable();
            $table->unsignedSmallInteger('verification_delay_days')->nullable();
        });

        if (DB::getDriverName() === 'pgsql') {
            DB::statement('ALTER TABLE qms_nonconformities DROP CONSTRAINT IF EXISTS qms_nonconformities_status_check');
            DB::statement("ALTER TABLE qms_nonconformities ADD CONSTRAINT qms_nonconformities_status_check CHECK (status IN ('open', 'investigating', 'containment', 'rca_in_progress', 'capa_in_progress', 'verification', 'closed', 'cancelled'))");
        }

        Schema::create('qms_evidence', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('nonconformity_id')->nullable()->constrained('qms_nonconformities')->cascadeOnDelete();
            $table->foreignUuid('capa_action_id')->nullable()->constrained('qms_capa_actions')->cascadeOnDelete();
            $table->string('kind', 20)->default('document');
            $table->string('disk', 40);
            $table->string('path', 500);
            $table->string('original_name', 255);
            $table->string('mime_type', 120);
            $table->unsignedBigInteger('size_bytes');
            $table->string('caption', 255)->nullable();
            $table->uuid('uploaded_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'nonconformity_id']);
            $table->index(['tenant_id', 'capa_action_id']);
        });

        Schema::create('qms_nonconformity_events', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('nonconformity_id')->constrained('qms_nonconformities')->cascadeOnDelete();
            $table->string('event', 60);
            $table->string('from_status', 30)->nullable();
            $table->string('to_status', 30)->nullable();
            $table->uuid('actor_id')->nullable();
            $table->json('payload')->nullable();
            $table->unsignedInteger('seq');
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['nonconformity_id', 'seq']);
        });

        Schema::create('qms_rca_analyses', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('nonconformity_id')->constrained('qms_nonconformities')->cascadeOnDelete();
            $table->string('method', 20);
            $table->string('problem_statement', 1000);
            $table->text('root_cause')->nullable();
            $table->text('verification_notes')->nullable();
            $table->json('content');
            $table->string('status', 20)->default('draft');
            $table->uuid('created_by')->nullable();
            $table->timestamp('concluded_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'nonconformity_id', 'method']);
        });

        if (DB::getDriverName() === 'pgsql') {
            DB::statement("ALTER TABLE qms_rca_analyses ADD CONSTRAINT qms_rca_analyses_method_check CHECK (method IN ('five_whys', 'ishikawa', 'eight_d'))");
            DB::statement("ALTER TABLE qms_rca_analyses ADD CONSTRAINT qms_rca_analyses_status_check CHECK (status IN ('draft', 'concluded'))");
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('qms_rca_analyses');
        Schema::dropIfExists('qms_nonconformity_events');
        Schema::dropIfExists('qms_evidence');

        Schema::table('qms_capa_actions', function (Blueprint $table): void {
            $table->dropColumn(['root_cause_analysis_id', 'follow_up_of_id', 'implementation_notes', 'verification_criteria', 'verification_delay_days']);
        });

        Schema::table('qms_nonconformities', function (Blueprint $table): void {
            $table->dropIndex(['tenant_id', 'due_date']);
            $table->dropColumn(['priority', 'department', 'due_date', 'product_id', 'stock_lot_id', 'lot_number', 'purchase_order_id', 'sales_order_id', 'production_order_id', 'inspection_plan_id', 'affected_quantity', 'blocked_quantity', 'containment_type', 'containment_completed_at', 'non_quality_cost', 'cost_currency']);
        });

        if (DB::getDriverName() === 'pgsql') {
            DB::statement('ALTER TABLE qms_nonconformities DROP CONSTRAINT IF EXISTS qms_nonconformities_status_check');
            DB::statement("ALTER TABLE qms_nonconformities ADD CONSTRAINT qms_nonconformities_status_check CHECK (status IN ('open', 'investigating', 'capa_in_progress', 'closed', 'cancelled'))");
        }
    }
};
