<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Automated ISO 9001 vendor rating of the supplier portal: one weighting and threshold profile per company and the
     * history of the computed snapshots (per-KPI values, weights and samples, total score, tier, delta against the
     * previous snapshot, blocking reasons). Suppliers are referenced by id. The tier, the trigger and the idempotency
     * key are validated by the application so the schema runs on every database engine.
     */
    public function up(): void
    {
        Schema::create('sp_vendor_rating_profiles', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->decimal('weight_delivery', 5, 2)->default(40);
            $table->decimal('weight_quality', 5, 2)->default(30);
            $table->decimal('weight_price', 5, 2)->default(15);
            $table->decimal('weight_compliance', 5, 2)->default(15);
            $table->decimal('threshold_a', 5, 2)->default(85);
            $table->decimal('threshold_b', 5, 2)->default(70);
            $table->decimal('threshold_c', 5, 2)->default(50);
            $table->unsignedSmallInteger('window_months')->default(12);
            $table->uuid('updated_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique('tenant_id', 'sp_vr_profiles_tenant_unique');
        });

        Schema::create('sp_vendor_rating_snapshots', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->date('period_from');
            $table->date('period_to');
            $table->string('trigger', 12);
            $table->string('idempotency_key', 40)->nullable();
            $table->json('kpis');
            $table->json('weights');
            $table->decimal('total_score', 5, 2)->nullable();
            $table->string('tier', 10)->nullable();
            $table->decimal('previous_score', 5, 2)->nullable();
            $table->string('previous_tier', 10)->nullable();
            $table->decimal('score_delta', 6, 2)->nullable();
            $table->json('blocking_reasons')->nullable();
            $table->boolean('is_latest')->default(false);
            $table->timestamp('computed_at');
            $table->timestamps();
            $table->softDeletes();

            // A scheduled snapshot is unique per supplier and period end; event snapshots are unique per supplier and day.
            // Manual snapshots carry no key (NULLs never collide), so every manual run is kept.
            $table->unique(['tenant_id', 'supplier_id', 'idempotency_key'], 'sp_vr_snapshots_idempotent');
            $table->index(['tenant_id', 'supplier_id', 'is_latest'], 'sp_vr_snapshots_latest');
            $table->index(['tenant_id', 'is_latest', 'tier'], 'sp_vr_snapshots_tier');
            $table->index(['tenant_id', 'supplier_id', 'computed_at'], 'sp_vr_snapshots_history');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('sp_vendor_rating_snapshots');
        Schema::dropIfExists('sp_vendor_rating_profiles');
    }
};
