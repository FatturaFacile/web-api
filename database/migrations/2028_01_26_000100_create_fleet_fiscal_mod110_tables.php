<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Fleet and company vehicle management (Mod 110): fiscal profile of the vehicle (powertrain, ACI tariff, usage classification,
     * IT/CH jurisdiction), alert state of the compliance deadlines and of the lease mileage cap, the ACI tariff lookup, the expense
     * and fuel log with its VAT / direct tax split, the fuel card and Telepass import batches, the pool vehicle bookings and the
     * monthly fringe benefit results that feed payroll (Mod 077 / 076) and the Swiss VAT return (Mod 024). Extends the Fleet module
     * tables (columns only, no data is rewritten) and adds new tables; everything works on SQLite and PostgreSQL.
     */
    public function up(): void
    {
        $this->extendVehicles();
        $this->extendAssignments();
        $this->extendDeadlines();
        $this->createAciTariffs();
        $this->createImportBatches();
        $this->createExpenseLogs();
        $this->createPoolBookings();
        $this->createFringeBenefitResults();
    }

    public function down(): void
    {
        foreach (['fleet_fringe_benefit_results', 'fleet_pool_bookings', 'fleet_expense_logs', 'fleet_import_batches', 'fleet_aci_tariffs'] as $table) {
            Schema::dropIfExists($table);
        }

        $this->dropColumns('fleet_deadlines', ['alert_stage', 'last_alerted_at', 'contract_mileage_limit_km', 'completed_at']);
        $this->dropColumns('fleet_vehicle_assignments', ['usage_classification', 'employee_monthly_withholding_gross']);
        $this->dropColumns('fleet_vehicles', [
            'legal_entity_id', 'fiscal_jurisdiction', 'registration_date', 'assignment_date', 'powertrain_type', 'co2_emissions_g_per_km',
            'aci_annual_tariff_per_km', 'acquisition_type', 'purchase_or_catalog_price_gross', 'purchase_price_net_vat', 'contract_start_date',
            'contract_start_odometer_km', 'contract_mileage_limit_km', 'usage_classification', 'employee_monthly_withholding_gross',
            'cost_center_id', 'lease_cap_alert_stage',
        ]);
    }

    private function extendVehicles(): void
    {
        Schema::table('fleet_vehicles', function (Blueprint $table): void {
            $columns = [
                'legal_entity_id' => fn () => $table->uuid('legal_entity_id')->nullable()->index(),
                'fiscal_jurisdiction' => fn () => $table->string('fiscal_jurisdiction', 2)->default('IT'),
                'registration_date' => fn () => $table->date('registration_date')->nullable(),
                'assignment_date' => fn () => $table->date('assignment_date')->nullable(),
                'powertrain_type' => fn () => $table->string('powertrain_type', 10)->default('ice'),
                'co2_emissions_g_per_km' => fn () => $table->unsignedSmallInteger('co2_emissions_g_per_km')->nullable(),
                'aci_annual_tariff_per_km' => fn () => $table->decimal('aci_annual_tariff_per_km', 10, 4)->nullable(),
                'acquisition_type' => fn () => $table->string('acquisition_type', 30)->default('owned_fixed_asset'),
                'purchase_or_catalog_price_gross' => fn () => $table->decimal('purchase_or_catalog_price_gross', 14, 2)->nullable(),
                'purchase_price_net_vat' => fn () => $table->decimal('purchase_price_net_vat', 14, 2)->nullable(),
                'contract_start_date' => fn () => $table->date('contract_start_date')->nullable(),
                'contract_start_odometer_km' => fn () => $table->unsignedBigInteger('contract_start_odometer_km')->nullable(),
                'contract_mileage_limit_km' => fn () => $table->unsignedBigInteger('contract_mileage_limit_km')->nullable(),
                'usage_classification' => fn () => $table->string('usage_classification', 40)->default('unassigned_business'),
                'employee_monthly_withholding_gross' => fn () => $table->decimal('employee_monthly_withholding_gross', 12, 2)->default(0),
                'cost_center_id' => fn () => $table->uuid('cost_center_id')->nullable()->index(),
                'lease_cap_alert_stage' => fn () => $table->string('lease_cap_alert_stage', 20)->nullable(),
            ];

            foreach ($columns as $name => $define) {
                if (! Schema::hasColumn('fleet_vehicles', $name)) {
                    $define();
                }
            }
        });
    }

    private function extendAssignments(): void
    {
        Schema::table('fleet_vehicle_assignments', function (Blueprint $table): void {
            if (! Schema::hasColumn('fleet_vehicle_assignments', 'usage_classification')) {
                $table->string('usage_classification', 40)->nullable();
            }

            if (! Schema::hasColumn('fleet_vehicle_assignments', 'employee_monthly_withholding_gross')) {
                $table->decimal('employee_monthly_withholding_gross', 12, 2)->default(0);
            }
        });
    }

    private function extendDeadlines(): void
    {
        Schema::table('fleet_deadlines', function (Blueprint $table): void {
            if (! Schema::hasColumn('fleet_deadlines', 'alert_stage')) {
                $table->string('alert_stage', 10)->nullable();
            }

            if (! Schema::hasColumn('fleet_deadlines', 'last_alerted_at')) {
                $table->timestamp('last_alerted_at')->nullable();
            }

            if (! Schema::hasColumn('fleet_deadlines', 'contract_mileage_limit_km')) {
                $table->unsignedBigInteger('contract_mileage_limit_km')->nullable();
            }

            if (! Schema::hasColumn('fleet_deadlines', 'completed_at')) {
                $table->timestamp('completed_at')->nullable();
            }
        });
    }

    private function createAciTariffs(): void
    {
        if (Schema::hasTable('fleet_aci_tariffs')) {
            return;
        }

        Schema::create('fleet_aci_tariffs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('make', 80);
            $table->string('model', 80)->nullable();
            $table->string('powertrain_type', 10);
            $table->unsignedSmallInteger('tariff_year');
            $table->decimal('tariff_per_km', 10, 4);
            $table->string('source', 160)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'make', 'powertrain_type', 'tariff_year'], 'fleet_aci_lookup');
        });
    }

    private function createImportBatches(): void
    {
        if (Schema::hasTable('fleet_import_batches')) {
            return;
        }

        Schema::create('fleet_import_batches', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('provider', 20);
            $table->string('source_filename', 190)->nullable();
            $table->string('file_hash', 64);
            $table->unsignedInteger('total_rows')->default(0);
            $table->unsignedInteger('imported_rows')->default(0);
            $table->unsignedInteger('duplicate_rows')->default(0);
            $table->unsignedInteger('error_rows')->default(0);
            $table->json('errors')->nullable();
            $table->json('column_mapping')->nullable();
            $table->string('status', 20)->default('completed');
            $table->uuid('imported_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'created_at']);
            $table->index(['tenant_id', 'file_hash']);
        });
    }

    private function createExpenseLogs(): void
    {
        if (Schema::hasTable('fleet_expense_logs')) {
            return;
        }

        Schema::create('fleet_expense_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('vehicle_id')->constrained('fleet_vehicles')->cascadeOnDelete();
            $table->date('transaction_date');
            $table->string('expense_category', 30);
            $table->string('fuel_type', 20)->nullable();
            $table->decimal('fuel_liters_or_kwh', 12, 3)->nullable();
            $table->unsignedBigInteger('odometer_km')->nullable();
            $table->unsignedBigInteger('distance_km')->nullable();
            $table->decimal('net_amount', 14, 2);
            $table->decimal('vat_amount', 14, 2)->default(0);
            $table->decimal('gross_amount', 14, 2);
            $table->string('currency', 3)->default('EUR');
            $table->string('fiscal_jurisdiction', 2)->default('IT');
            $table->string('usage_classification', 40)->nullable();
            $table->decimal('deductible_vat_percent', 5, 2)->default(0);
            $table->decimal('non_deductible_vat_amount', 14, 2)->default(0);
            $table->decimal('deductible_cost_percent', 5, 2)->default(0);
            $table->decimal('deductible_cost_amount', 14, 2)->default(0);
            $table->uuid('vendor_invoice_id')->nullable()->index();
            $table->string('vendor', 160)->nullable();
            $table->string('external_reference', 190)->nullable();
            $table->string('source', 10)->default('manual');
            $table->uuid('import_batch_id')->nullable()->index();
            $table->uuid('esg_activity_id')->nullable();
            $table->string('esg_status', 20)->nullable();
            $table->decimal('esg_co2e_kg', 16, 4)->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'vehicle_id', 'transaction_date']);
            $table->index(['tenant_id', 'external_reference']);
            $table->index(['tenant_id', 'expense_category']);
        });
    }

    private function createPoolBookings(): void
    {
        if (Schema::hasTable('fleet_pool_bookings')) {
            return;
        }

        Schema::create('fleet_pool_bookings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('vehicle_id')->constrained('fleet_vehicles')->cascadeOnDelete();
            $table->uuid('employee_id')->index();
            $table->dateTime('start_datetime');
            $table->dateTime('end_datetime');
            $table->unsignedBigInteger('start_odometer_km')->nullable();
            $table->unsignedBigInteger('end_odometer_km')->nullable();
            $table->string('purpose', 255)->nullable();
            $table->text('damage_check_notes')->nullable();
            $table->string('status', 20)->default('booked');
            $table->timestamp('started_at')->nullable();
            $table->timestamp('completed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'vehicle_id', 'start_datetime']);
            $table->index(['tenant_id', 'status']);
        });
    }

    private function createFringeBenefitResults(): void
    {
        if (Schema::hasTable('fleet_fringe_benefit_results')) {
            return;
        }

        Schema::create('fleet_fringe_benefit_results', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('vehicle_id')->constrained('fleet_vehicles')->cascadeOnDelete();
            $table->uuid('assignment_id')->nullable()->index();
            $table->uuid('employee_id')->nullable()->index();
            $table->uuid('legal_entity_id')->nullable();
            $table->string('period', 7);
            $table->string('jurisdiction', 2);
            $table->string('currency', 3)->default('EUR');
            $table->string('regime', 30);
            $table->unsignedSmallInteger('assigned_days');
            $table->unsignedSmallInteger('days_in_month');
            $table->decimal('base_amount', 14, 2)->default(0);
            $table->decimal('percentage', 6, 2)->default(0);
            $table->decimal('gross_benefit', 14, 2)->default(0);
            $table->decimal('employee_withholding', 14, 2)->default(0);
            $table->decimal('net_benefit', 14, 2)->default(0);
            $table->decimal('vat_private_share', 14, 2)->default(0);
            $table->json('details')->nullable();
            $table->string('payroll_status', 20)->default('pending');
            $table->string('payroll_message', 255)->nullable();
            $table->timestamp('payroll_synced_at')->nullable();
            $table->uuid('swiss_vat_adjustment_id')->nullable();
            $table->timestamp('calculated_at');
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'period']);
            $table->index(['tenant_id', 'vehicle_id', 'period']);
        });
    }

    /**
     * @param  list<string>  $columns
     */
    private function dropColumns(string $tableName, array $columns): void
    {
        $existing = array_values(array_filter($columns, static fn (string $column): bool => Schema::hasColumn($tableName, $column)));

        if ($existing === []) {
            return;
        }

        Schema::table($tableName, function (Blueprint $table) use ($existing): void {
            $table->dropColumn($existing);
        });
    }
};
