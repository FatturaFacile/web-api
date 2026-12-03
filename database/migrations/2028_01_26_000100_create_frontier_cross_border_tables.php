<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Cross-border (IT-CH) frontier workers, issue #289: the municipalities of the 20 km border zone, the daily work location
     * ledger behind the 25 % teleworking threshold, the frozen Art. 165 TUIR statements, and the profile columns that decide
     * the old/new regime. A municipality row without tenant is generic: shared and read-only for the companies.
     */
    public function up(): void
    {
        Schema::create('payroll_frontier_municipalities', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('istat_code', 6);
            $table->string('name', 120);
            $table->string('province', 2)->nullable();
            $table->decimal('distance_km', 5, 1)->nullable();
            $table->boolean('in_border_zone')->default(true);
            $table->boolean('verified')->default(false);
            $table->string('source', 255)->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'istat_code']);
            $table->index('istat_code');
        });

        Schema::create('payroll_frontier_work_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->date('work_date');
            $table->string('location', 30);
            $table->decimal('day_fraction', 3, 2)->default(1);
            $table->string('source', 20)->default('manual');
            $table->string('note', 255)->nullable();
            $this->audit($table);

            $table->unique(['employee_id', 'work_date']);
            $table->index(['tenant_id', 'work_date']);
        });

        Schema::create('payroll_frontier_tax_statements', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->unsignedSmallInteger('year');
            $table->string('regime', 20);
            $table->decimal('exchange_rate', 12, 6);
            $table->decimal('gross_eur', 18, 2)->default(0);
            $table->decimal('taxable_base_eur', 18, 2)->default(0);
            $table->decimal('swiss_tax_paid_eur', 18, 2)->default(0);
            $table->decimal('credit_art165_eur', 18, 2)->default(0);
            $table->decimal('residual_irpef_eur', 18, 2)->default(0);
            $table->json('figures');
            $table->timestamp('generated_at');
            $table->uuid('generated_by')->nullable();
            $this->audit($table);

            $table->unique(['employee_id', 'year']);
            $table->index(['tenant_id', 'year']);
        });

        Schema::table('payroll_employee_profiles', function (Blueprint $table): void {
            $table->string('frontier_municipality_istat', 6)->nullable();
            $table->date('frontier_continuous_since')->nullable();
            $table->boolean('frontier_employment_interrupted')->default(false);
        });
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    public function down(): void
    {
        Schema::table('payroll_employee_profiles', function (Blueprint $table): void {
            $table->dropColumn(['frontier_municipality_istat', 'frontier_continuous_since', 'frontier_employment_interrupted']);
        });
        Schema::dropIfExists('payroll_frontier_tax_statements');
        Schema::dropIfExists('payroll_frontier_work_logs');
        Schema::dropIfExists('payroll_frontier_municipalities');
    }
};
