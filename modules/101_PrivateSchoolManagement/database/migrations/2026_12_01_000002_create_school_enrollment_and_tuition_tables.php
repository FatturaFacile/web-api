<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('school_students')) {
            Schema::create('school_students', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->string('student_code', 32);
                $table->string('first_name', 100);
                $table->string('last_name', 100);
                $table->date('birth_date');
                $table->string('fiscal_code', 32)->nullable();
                $table->string('nationality', 8)->default('CH');
                $table->boolean('bes_flag')->default(false);
                $table->boolean('disability_flag')->default(false);
                $table->text('health_notes')->nullable();
                $table->uuid('user_id')->nullable()->index();
                $table->timestamps();
                $table->unique(['tenant_id', 'student_code']);
            });
        }

        if (! Schema::hasTable('school_student_guardians')) {
            Schema::create('school_student_guardians', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('student_id')->index();
                $table->string('first_name', 100);
                $table->string('last_name', 100);
                $table->string('relationship', 32)->default('parent');
                $table->string('email', 160)->nullable();
                $table->string('phone', 40)->nullable();
                $table->string('fiscal_code', 32)->nullable();
                $table->decimal('payer_allocation_percent', 5, 2)->default(100.00);
                $table->boolean('is_primary_payer')->default(true);
                $table->boolean('tax_730_opt_out')->default(false);
                $table->uuid('user_id')->nullable()->index();
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_enrollment_contracts')) {
            Schema::create('school_enrollment_contracts', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('academic_year_id')->index();
                $table->uuid('student_id')->index();
                $table->uuid('class_id')->index();
                $table->string('contract_number', 48);
                $table->string('school_level', 48);
                $table->string('status', 32)->default('active');
                $table->bigInteger('annual_tuition_cents')->default(0);
                $table->bigInteger('sibling_discount_cents')->default(0);
                $table->bigInteger('scholarship_cents')->default(0);
                $table->bigInteger('boarding_package_cents')->default(0);
                $table->bigInteger('optional_services_cents')->default(0);
                $table->bigInteger('net_annual_total_cents')->default(0);
                $table->unsignedInteger('installment_count')->default(10);
                $table->boolean('arrears_locked')->default(false);
                $table->uuid('arrears_override_by')->nullable();
                $table->text('arrears_override_reason')->nullable();
                $table->timestamp('arrears_override_at')->nullable();
                $table->string('fiscal_regime', 16)->default('IT');
                $table->timestamps();
                $table->unique(['tenant_id', 'contract_number']);
            });
        }

        if (! Schema::hasTable('school_optional_services')) {
            Schema::create('school_optional_services', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('contract_id')->index();
                $table->string('service_type', 48);
                $table->string('name', 140);
                $table->string('billing_mode', 24)->default('recurring');
                $table->bigInteger('unit_price_cents')->default(0);
                $table->unsignedInteger('quantity')->default(1);
                $table->bigInteger('total_cents')->default(0);
                $table->boolean('is_active')->default(true);
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_tuition_installments')) {
            Schema::create('school_tuition_installments', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('contract_id')->index();
                $table->uuid('guardian_id')->nullable()->index();
                $table->unsignedInteger('installment_number');
                $table->date('due_date');
                $table->bigInteger('amount_cents');
                $table->bigInteger('stamp_duty_cents')->default(0);
                $table->bigInteger('paid_amount_cents')->default(0);
                $table->string('status', 32)->default('pending');
                $table->string('payment_rail', 32)->default('sepa_sdd');
                $table->string('payment_reference', 120)->nullable();
                $table->string('vat_exemption_code', 64)->default('IT_ART10_N20');
                $table->string('invoice_number', 64)->nullable();
                $table->timestamp('issued_at')->nullable();
                $table->timestamp('paid_at')->nullable();
                $table->unsignedInteger('tax_year')->nullable();
                $table->boolean('is_eligible_730')->default(true);
                $table->boolean('is_voluntary_donation')->default(false);
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_metered_consumptions')) {
            Schema::create('school_metered_consumptions', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('contract_id')->index();
                $table->string('service_type', 48);
                $table->date('consumption_date');
                $table->string('description', 200);
                $table->unsignedInteger('quantity')->default(1);
                $table->bigInteger('unit_price_cents');
                $table->bigInteger('total_cents');
                $table->uuid('billed_installment_id')->nullable()->index();
                $table->timestamps();
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('school_metered_consumptions');
        Schema::dropIfExists('school_tuition_installments');
        Schema::dropIfExists('school_optional_services');
        Schema::dropIfExists('school_enrollment_contracts');
        Schema::dropIfExists('school_student_guardians');
        Schema::dropIfExists('school_students');
    }
};
