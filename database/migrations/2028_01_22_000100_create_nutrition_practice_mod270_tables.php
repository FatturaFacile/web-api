<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #516 (Mod 270) — nutrition practice vertical (biologist nutritionists, dietitians, medical dietologists; IT and CH): the patient clinical record,
 * the care packages (first visit + N follow-ups), the anthropometric and BIA measurements, the weekly meal plans with their items and shopping lists, the
 * patient food diary, the food reference table used by the isocaloric substitutions, and the billing profile and documents bridged to the invoicing engine
 * (ENPAB / ENPAM, art. 10 n. 18, stamp duty, Sistema TS, Tariff 590). Tenant isolation is the application level TenantScope (nullable tenant_id on every row;
 * null rows are global read-only reference data). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->records();
        $this->packages();
        $this->measurements();
        $this->mealPlans();
        $this->diaries();
        $this->billing();
    }

    public function down(): void
    {
        foreach ([
            'nutrition_billing_documents', 'nutrition_billing_profiles', 'nutrition_food_references', 'patient_food_diaries', 'meal_plan_shopping_lists',
            'meal_plan_items', 'meal_plans', 'bia_measurements', 'nutrition_care_packages', 'nutrition_records',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function records(): void
    {
        if (Schema::hasTable('nutrition_records')) {
            return;
        }

        Schema::create('nutrition_records', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            // Portal account of the patient (patient app): a member may only read and write the record linked to the own user.
            $table->uuid('patient_user_id')->nullable();
            $table->string('record_code', 40);
            $table->string('patient_name', 160);
            $table->string('biological_sex', 10);
            $table->date('birth_date');
            $table->decimal('height_cm', 5, 1);
            $table->decimal('activity_level_pal', 4, 2)->default(1.40);
            $table->text('clinical_notes')->nullable();
            $table->json('allergies_intolerances')->nullable();
            $table->json('pathological_conditions')->nullable();
            $table->string('physiological_state', 30)->default('standard');
            $table->decimal('target_weight_kg', 5, 1)->nullable();
            $table->unsignedInteger('target_kcal')->nullable();
            $table->json('macro_split_target')->nullable();
            $table->string('practitioner_category', 30);
            $table->string('professional_register_number', 60)->nullable();
            // Consent tracking (Swiss nLPD, GDPR): the Sistema TS opposition is the patient's right to keep the expenses out of the pre-filled tax return.
            $table->dateTime('informed_consent_at')->nullable();
            $table->string('privacy_policy_version', 20)->nullable();
            $table->boolean('sistema_ts_opt_out')->default(false);
            $table->string('status', 20)->default('active');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'record_code'], 'nutrec_code_uq');
            $table->index(['tenant_id', 'status'], 'nutrec_status_idx');
            $table->index(['tenant_id', 'customer_id'], 'nutrec_customer_idx');
            $table->index(['patient_user_id'], 'nutrec_user_idx');
        });
    }

    private function packages(): void
    {
        if (Schema::hasTable('nutrition_care_packages')) {
            return;
        }

        Schema::create('nutrition_care_packages', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('nutrition_record_id')->constrained('nutrition_records')->cascadeOnDelete();
            $table->string('name', 160);
            // 1 initial visit + N follow-ups: total_visits = 1 + N, every recorded visit consumes one.
            $table->unsignedSmallInteger('follow_up_visits_included')->default(0);
            $table->unsignedSmallInteger('total_visits_count')->default(1);
            $table->unsignedSmallInteger('used_visits_count')->default(0);
            $table->unsignedSmallInteger('remaining_visits_count')->default(1);
            $table->decimal('total_price', 12, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->date('validity_expires_at')->nullable();
            $table->unsignedSmallInteger('follow_up_interval_days')->default(30);
            $table->date('next_recommended_visit_date')->nullable();
            $table->string('reminder_channel', 12)->default('email');
            $table->unsignedSmallInteger('reminder_days_before')->default(2);
            $table->dateTime('last_reminder_sent_at')->nullable();
            $table->date('last_reminder_visit_date')->nullable();
            $table->string('status', 20)->default('active');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status', 'next_recommended_visit_date'], 'nutpkg_due_idx');
            $table->index(['nutrition_record_id'], 'nutpkg_record_idx');
        });
    }

    private function measurements(): void
    {
        if (Schema::hasTable('bia_measurements')) {
            return;
        }

        Schema::create('bia_measurements', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('nutrition_record_id')->constrained('nutrition_records')->cascadeOnDelete();
            $table->foreignUuid('care_package_id')->nullable()->constrained('nutrition_care_packages')->nullOnDelete();
            $table->string('visit_type', 12)->default('initial');
            $table->dateTime('measured_at');
            $table->decimal('weight_kg', 5, 2);
            $table->decimal('height_cm', 5, 1);
            $table->decimal('waist_cm', 5, 1)->nullable();
            $table->decimal('hip_cm', 5, 1)->nullable();
            $table->decimal('neck_cm', 5, 1)->nullable();
            $table->decimal('arm_circumference_cm', 5, 1)->nullable();
            $table->decimal('thigh_circumference_cm', 5, 1)->nullable();
            $table->json('skinfolds')->nullable();
            // Raw bioelectrical impedance (single frequency, 50 kHz by default).
            $table->decimal('resistance_rz_ohm', 7, 1)->nullable();
            $table->decimal('reactance_xc_ohm', 7, 1)->nullable();
            $table->decimal('frequency_khz', 6, 1)->default(50);
            // Body composition.
            $table->decimal('fat_mass_kg', 5, 2)->nullable();
            $table->decimal('fat_mass_pct', 5, 2)->nullable();
            $table->decimal('fat_free_mass_kg', 5, 2)->nullable();
            $table->decimal('fat_free_mass_pct', 5, 2)->nullable();
            $table->decimal('skeletal_muscle_mass_kg', 5, 2)->nullable();
            $table->decimal('tbw_liters', 5, 2)->nullable();
            $table->decimal('tbw_pct', 5, 2)->nullable();
            $table->decimal('ecw_liters', 5, 2)->nullable();
            $table->decimal('ecw_pct', 5, 2)->nullable();
            $table->decimal('icw_liters', 5, 2)->nullable();
            $table->decimal('icw_pct', 5, 2)->nullable();
            $table->decimal('ecw_tbw_ratio', 5, 3)->nullable();
            $table->decimal('phase_angle_deg', 4, 2)->nullable();
            $table->decimal('bcm_kg', 5, 2)->nullable();
            // Derived by the clinical engine at save time.
            $table->decimal('bmi', 5, 2)->nullable();
            $table->decimal('whr', 4, 3)->nullable();
            $table->decimal('whtr', 4, 3)->nullable();
            $table->decimal('body_density', 6, 4)->nullable();
            $table->decimal('skinfold_fat_pct_jp3', 5, 2)->nullable();
            $table->decimal('skinfold_fat_pct_jp7', 5, 2)->nullable();
            $table->decimal('skinfold_fat_pct_dw', 5, 2)->nullable();
            $table->unsignedInteger('bmr_mifflin_kcal')->nullable();
            $table->unsignedInteger('bmr_harris_benedict_kcal')->nullable();
            $table->unsignedInteger('bmr_katch_mcardle_kcal')->nullable();
            $table->unsignedInteger('tdee_kcal')->nullable();
            $table->decimal('phase_angle_percentile', 5, 1)->nullable();
            $table->string('hydration_status', 12)->nullable();
            $table->json('derived')->nullable();
            $table->text('practitioner_notes')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['nutrition_record_id', 'measured_at'], 'nutbia_record_date_idx');
            $table->index(['care_package_id'], 'nutbia_package_idx');
        });
    }

    private function mealPlans(): void
    {
        if (! Schema::hasTable('meal_plans')) {
            Schema::create('meal_plans', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('nutrition_record_id')->constrained('nutrition_records')->cascadeOnDelete();
                $table->string('title', 160);
                $table->date('start_date');
                $table->date('end_date')->nullable();
                $table->unsignedInteger('daily_kcal_target')->nullable();
                $table->json('macros_target')->nullable();
                $table->unsignedInteger('hydration_target_ml')->nullable();
                $table->unsignedSmallInteger('daily_water_reminder_interval_min')->nullable();
                $table->dateTime('published_to_app_at')->nullable();
                $table->unsignedInteger('app_sync_version')->default(0);
                $table->string('status', 12)->default('draft');
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['nutrition_record_id', 'status'], 'nutmp_record_status_idx');
            });
        }

        if (! Schema::hasTable('meal_plan_items')) {
            Schema::create('meal_plan_items', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('meal_plan_id')->constrained('meal_plans')->cascadeOnDelete();
                $table->foreignUuid('food_reference_id')->nullable();
                $table->unsignedTinyInteger('day_of_week');
                $table->string('meal_slot', 20);
                $table->string('food_name', 160);
                $table->string('food_category', 24)->default('beverages_other');
                $table->decimal('quantity_grams', 8, 1);
                $table->decimal('kcal', 8, 1)->default(0);
                $table->decimal('proteins_g', 7, 1)->default(0);
                $table->decimal('carbs_g', 7, 1)->default(0);
                $table->decimal('fats_g', 7, 1)->default(0);
                $table->decimal('fiber_g', 7, 1)->default(0);
                $table->text('preparation_notes')->nullable();
                $table->json('allowed_substitutions')->nullable();
                $table->unsignedSmallInteger('sort_order')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['meal_plan_id', 'day_of_week', 'meal_slot'], 'nutmpi_day_slot_idx');
            });
        }

        if (! Schema::hasTable('meal_plan_shopping_lists')) {
            Schema::create('meal_plan_shopping_lists', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('meal_plan_id')->constrained('meal_plans')->cascadeOnDelete();
                $table->json('pantry_exclusions')->nullable();
                $table->json('items');
                $table->decimal('total_weight_grams', 10, 1)->default(0);
                $table->unsignedInteger('total_units')->default(0);
                $table->dateTime('generated_at');
                $table->timestamps();
                $table->softDeletes();

                $table->index(['meal_plan_id'], 'nutmpsl_plan_idx');
            });
        }
    }

    private function diaries(): void
    {
        if (! Schema::hasTable('patient_food_diaries')) {
            Schema::create('patient_food_diaries', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('nutrition_record_id')->constrained('nutrition_records')->cascadeOnDelete();
                $table->foreignUuid('meal_plan_id')->nullable()->constrained('meal_plans')->nullOnDelete();
                $table->dateTime('logged_at');
                $table->string('meal_slot', 20);
                $table->string('adherence_status', 12)->default('followed');
                $table->json('actual_foods')->nullable();
                $table->unsignedInteger('estimated_kcal')->nullable();
                $table->unsignedInteger('water_intake_ml')->default(0);
                $table->unsignedTinyInteger('hunger_level_1_5')->nullable();
                $table->unsignedTinyInteger('satiety_level_1_5')->nullable();
                $table->string('mood_energy_tag', 40)->nullable();
                $table->json('photo_storage_paths')->nullable();
                $table->text('patient_comment')->nullable();
                $table->text('practitioner_feedback')->nullable();
                $table->dateTime('reviewed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['nutrition_record_id', 'logged_at'], 'nutdiary_record_date_idx');
                $table->index(['tenant_id', 'reviewed_at'], 'nutdiary_review_idx');
            });
        }

        if (! Schema::hasTable('nutrition_food_references')) {
            Schema::create('nutrition_food_references', function (Blueprint $table): void {
                $this->base($table);
                $table->string('name', 160);
                $table->string('category', 24);
                $table->decimal('kcal_per_100g', 7, 1);
                $table->decimal('proteins_per_100g', 6, 1)->default(0);
                $table->decimal('carbs_per_100g', 6, 1)->default(0);
                $table->decimal('fats_per_100g', 6, 1)->default(0);
                $table->decimal('fiber_per_100g', 6, 1)->default(0);
                $table->decimal('unit_grams', 7, 1)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'category'], 'nutfood_category_idx');
            });
        }
    }

    private function billing(): void
    {
        if (! Schema::hasTable('nutrition_billing_profiles')) {
            Schema::create('nutrition_billing_profiles', function (Blueprint $table): void {
                $this->base($table);
                $table->string('jurisdiction', 2)->default('IT');
                $table->string('practitioner_category', 30)->default('biologist_nutritionist');
                $table->decimal('cassa_rate_override', 5, 2)->nullable();
                $table->decimal('wellness_vat_rate', 5, 2)->nullable();
                $table->boolean('bollo_charged_to_patient')->default(true);
                $table->boolean('sistema_ts_enabled')->default(true);
                $table->string('professional_register_number', 60)->nullable();
                $table->string('zsr_number', 20)->nullable();
                $table->string('gln', 20)->nullable();
                $table->string('canton', 2)->nullable();
                $table->decimal('tax_point_value', 6, 4)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id'], 'nutbp_tenant_uq');
            });
        }

        if (! Schema::hasTable('nutrition_billing_documents')) {
            Schema::create('nutrition_billing_documents', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('nutrition_record_id')->constrained('nutrition_records')->cascadeOnDelete();
                $table->foreignUuid('care_package_id')->nullable()->constrained('nutrition_care_packages')->nullOnDelete();
                $table->string('kind', 10)->default('invoice');
                $table->string('jurisdiction', 2);
                $table->string('service_kind', 12)->nullable();
                $table->string('currency', 3);
                $table->decimal('net_amount', 12, 2)->default(0);
                $table->decimal('social_security_amount', 12, 2)->default(0);
                $table->decimal('vat_amount', 12, 2)->default(0);
                $table->decimal('stamp_duty_amount', 12, 2)->default(0);
                $table->decimal('total_amount', 12, 2)->default(0);
                $table->json('breakdown');
                $table->foreignUuid('invoice_id')->nullable();
                $table->foreignUuid('health_expense_id')->nullable();
                $table->string('transmission_status', 16)->default('not_applicable');
                $table->string('transmission_protocol', 60)->nullable();
                $table->boolean('payment_traceable')->default(false);
                $table->text('xml_payload')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['nutrition_record_id', 'kind'], 'nutbd_record_idx');
                $table->index(['tenant_id', 'transmission_status'], 'nutbd_ts_idx');
            });
        }
    }
};
