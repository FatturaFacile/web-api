<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #646 (Mod 400) — university and higher education student information system: degree programs with their credit rule groups, the course catalog
 * and the prerequisite matrix, student careers with the life cycle audit trail, individual study plans, tuition assessments (Italian ISEE-U with PagoPA,
 * Swiss CIU/FHV with QR-bill), exam sessions and bookings with the FEQ sealed minutes, the immutable electronic booklet, Erasmus+/SEMP mobility, thesis and
 * graduation and the bilingual Diploma Supplement. Every row belongs to a tenant (application level TenantScope). Dialect-agnostic (SQLite and
 * PostgreSQL): JSON columns only, no engine specific types.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->programs();
        $this->careers();
        $this->exams();
        $this->graduation();
    }

    public function down(): void
    {
        foreach ([
            'uni_diploma_supplements', 'uni_thesis_graduations', 'uni_erasmus_semp_agreements', 'uni_transcript_records', 'uni_anvur_survey_responses',
            'uni_anvur_surveys', 'uni_exam_bookings', 'uni_exam_sessions', 'uni_tuition_isee_ciu_fees', 'uni_study_plans', 'uni_career_events',
            'uni_student_careers', 'uni_exam_prerequisites', 'uni_course_catalog_modules', 'uni_degree_programs',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function programs(): void
    {
        if (! Schema::hasTable('uni_degree_programs')) {
            Schema::create('uni_degree_programs', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 40);
                $table->string('name', 160);
                $table->string('level', 30);
                $table->string('jurisdiction', 2);
                $table->string('ministerial_class', 20)->nullable();
                $table->string('sius_federal_code', 30)->nullable();
                $table->string('academic_year_cohort', 9);
                $table->unsignedSmallInteger('required_credits_cfu_ects');
                $table->unsignedTinyInteger('standard_duration_years')->default(3);
                $table->string('degree_scale', 20);
                $table->json('graduation_formula')->nullable();
                $table->json('credit_rules')->nullable();
                $table->json('tuition_config')->nullable();
                $table->string('field_group', 30)->nullable();
                $table->string('host_canton', 2)->nullable();
                $table->string('creditor_fiscal_code', 16)->nullable();
                $table->string('creditor_iban', 34)->nullable();
                $table->boolean('is_active')->default(true);
                $this->audit($table);

                $table->unique(['tenant_id', 'code', 'academic_year_cohort'], 'uni_prog_tenant_code_cohort_uq');
                $table->index(['tenant_id', 'jurisdiction', 'is_active'], 'uni_prog_tenant_juris_idx');
            });
        }

        if (! Schema::hasTable('uni_course_catalog_modules')) {
            Schema::create('uni_course_catalog_modules', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('degree_program_id')->constrained('uni_degree_programs')->cascadeOnDelete();
                $table->string('code', 40);
                $table->string('name', 160);
                $table->string('ssd', 20)->nullable();
                $table->unsignedSmallInteger('cfu_ects');
                $table->unsignedSmallInteger('workload_hours');
                $table->unsignedTinyInteger('academic_year')->default(1);
                $table->unsignedTinyInteger('semester')->default(1);
                $table->string('taf_or_category', 20);
                $table->boolean('is_mandatory')->default(true);
                $table->uuid('teacher_id')->nullable();
                $table->string('teacher_name', 160)->nullable();
                $table->boolean('is_active')->default(true);
                $this->audit($table);

                $table->unique(['tenant_id', 'degree_program_id', 'code'], 'uni_course_tenant_prog_code_uq');
                $table->index(['tenant_id', 'degree_program_id', 'academic_year'], 'uni_course_tenant_prog_year_idx');
                $table->index(['tenant_id', 'teacher_id'], 'uni_course_tenant_teacher_idx');
            });
        }

        if (! Schema::hasTable('uni_exam_prerequisites')) {
            Schema::create('uni_exam_prerequisites', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('degree_program_id')->constrained('uni_degree_programs')->cascadeOnDelete();
                $table->foreignUuid('course_module_id')->constrained('uni_course_catalog_modules')->cascadeOnDelete();
                $table->foreignUuid('prerequisite_course_module_id')->constrained('uni_course_catalog_modules')->cascadeOnDelete();
                $table->string('rule_type', 20)->default('blocking_pass');
                $this->audit($table);

                $table->unique(['tenant_id', 'course_module_id', 'prerequisite_course_module_id'], 'uni_prereq_tenant_pair_uq');
                $table->index(['tenant_id', 'degree_program_id'], 'uni_prereq_tenant_prog_idx');
            });
        }
    }

    private function careers(): void
    {
        if (! Schema::hasTable('uni_student_careers')) {
            Schema::create('uni_student_careers', function (Blueprint $table): void {
                $this->base($table);
                $table->string('matricola_number', 30)->nullable();
                $table->string('sius_federal_id_ch', 30)->nullable();
                $table->uuid('contact_id')->nullable();
                $table->uuid('user_id')->nullable();
                $table->string('first_name', 100);
                $table->string('last_name', 100);
                $table->date('birth_date')->nullable();
                $table->string('fiscal_code', 20)->nullable();
                $table->string('email', 190)->nullable();
                $table->foreignUuid('degree_program_id')->constrained('uni_degree_programs')->cascadeOnDelete();
                $table->unsignedSmallInteger('cohort_year');
                $table->string('enrollment_status', 30)->default('pre_enrolled');
                $table->decimal('admission_score', 8, 2)->nullable();
                $table->unsignedInteger('admission_rank')->nullable();
                $table->string('tax_domicile_country', 2)->default('IT');
                $table->string('swiss_canton_of_origin', 2)->nullable();
                $table->decimal('isee_u_value', 12, 2)->nullable();
                $table->string('isee_u_protocol_inps', 40)->nullable();
                $table->decimal('arithmetic_gpa', 6, 3)->nullable();
                $table->decimal('weighted_gpa', 6, 3)->nullable();
                $table->decimal('projected_graduation_base', 6, 2)->nullable();
                $table->unsignedSmallInteger('earned_credits_cfu_ects')->default(0);
                $this->audit($table);

                $table->unique(['tenant_id', 'matricola_number'], 'uni_career_tenant_matricola_uq');
                $table->index(['tenant_id', 'degree_program_id', 'enrollment_status'], 'uni_career_tenant_prog_status_idx');
                $table->index(['tenant_id', 'user_id'], 'uni_career_tenant_user_idx');
                $table->index(['tenant_id', 'last_name', 'first_name'], 'uni_career_tenant_name_idx');
            });
        }

        if (! Schema::hasTable('uni_career_events')) {
            Schema::create('uni_career_events', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->string('event_type', 30);
                $table->date('event_date');
                $table->string('from_status', 30)->nullable();
                $table->string('to_status', 30)->nullable();
                $table->unsignedSmallInteger('validated_credits')->nullable();
                $table->string('counterpart_institution', 160)->nullable();
                $table->json('payload')->nullable();
                $table->text('notes')->nullable();
                $this->audit($table);

                $table->index(['tenant_id', 'student_career_id', 'event_date'], 'uni_event_tenant_career_date_idx');
            });
        }

        if (! Schema::hasTable('uni_study_plans')) {
            Schema::create('uni_study_plans', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->string('academic_year', 9);
                $table->string('status', 20)->default('draft');
                $table->string('curriculum', 120)->nullable();
                $table->json('selected_course_ids');
                $table->unsignedSmallInteger('total_credits')->default(0);
                $table->json('validation_diagnostics')->nullable();
                $table->timestamp('submitted_at')->nullable();
                $table->timestamp('decided_at')->nullable();
                $table->uuid('decided_by')->nullable();
                $table->text('rejection_reason')->nullable();
                $this->audit($table);

                $table->index(['tenant_id', 'student_career_id', 'status'], 'uni_plan_tenant_career_status_idx');
            });
        }

        if (! Schema::hasTable('uni_tuition_isee_ciu_fees')) {
            Schema::create('uni_tuition_isee_ciu_fees', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->uuid('assessment_id');
                $table->string('academic_year', 9);
                $table->string('regime', 20);
                $table->string('component', 30)->default('tuition');
                $table->boolean('no_tax_area_applied')->default(false);
                $table->unsignedSmallInteger('merit_cfu_by_aug10')->nullable();
                $table->decimal('merit_reduction_amount', 12, 2)->default(0);
                $table->boolean('dsu_scholarship_exempt')->default(false);
                $table->decimal('intercantonal_ciu_contribution_amount', 12, 2)->nullable();
                $table->string('intercantonal_debtor_canton', 2)->nullable();
                $table->unsignedTinyInteger('installment_number')->default(1);
                $table->unsignedTinyInteger('installments_total')->default(1);
                $table->decimal('amount', 12, 2);
                $table->string('currency', 3)->default('EUR');
                $table->date('due_date');
                $table->string('payment_status', 20)->default('pending');
                $table->timestamp('paid_at')->nullable();
                $table->string('pagopa_iuv_reference', 30)->nullable();
                $table->string('qr_bill_reference', 40)->nullable();
                $table->timestamp('reported_to_730_precompilato_at')->nullable();
                $this->audit($table);

                $table->index(['tenant_id', 'student_career_id', 'academic_year'], 'uni_fee_tenant_career_year_idx');
                $table->index(['tenant_id', 'payment_status', 'due_date'], 'uni_fee_tenant_status_due_idx');
                $table->index(['tenant_id', 'assessment_id'], 'uni_fee_tenant_assessment_idx');
            });
        }
    }

    private function exams(): void
    {
        if (! Schema::hasTable('uni_exam_sessions')) {
            Schema::create('uni_exam_sessions', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('course_module_id')->constrained('uni_course_catalog_modules')->cascadeOnDelete();
                $table->string('academic_year', 9);
                $table->string('session_name', 120);
                $table->dateTime('exam_date');
                $table->string('room', 60)->nullable();
                $table->uuid('commission_president_id')->nullable();
                $table->json('commission_members_json')->nullable();
                $table->string('status', 30)->default('open_booking');
                $table->unsignedSmallInteger('decision_window_days')->nullable();
                $table->timestamp('grades_published_at')->nullable();
                $table->string('feq_signature_hash', 64)->nullable();
                $table->timestamp('feq_signed_at')->nullable();
                $table->json('feq_signer_certificate_meta')->nullable();
                $this->audit($table);

                $table->index(['tenant_id', 'course_module_id', 'exam_date'], 'uni_session_tenant_course_date_idx');
                $table->index(['tenant_id', 'status'], 'uni_session_tenant_status_idx');
            });
        }

        if (! Schema::hasTable('uni_exam_bookings')) {
            Schema::create('uni_exam_bookings', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('exam_session_id')->constrained('uni_exam_sessions')->cascadeOnDelete();
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->boolean('anvur_survey_completed')->default(false);
                $table->string('booking_status', 20)->default('booked');
                $table->decimal('raw_grade', 5, 2)->nullable();
                $table->string('grade_label', 10)->nullable();
                $table->boolean('cum_laude')->default(false);
                $table->boolean('is_passed')->nullable();
                $table->string('student_decision', 40)->default('pending');
                $table->timestamp('decision_deadline_at')->nullable();
                $table->timestamp('decided_at')->nullable();
                $this->audit($table);

                $table->unique(['tenant_id', 'exam_session_id', 'student_career_id'], 'uni_booking_tenant_session_career_uq');
                $table->index(['tenant_id', 'student_career_id', 'booking_status'], 'uni_booking_tenant_career_status_idx');
            });
        }

        if (! Schema::hasTable('uni_anvur_surveys')) {
            Schema::create('uni_anvur_surveys', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->foreignUuid('course_module_id')->constrained('uni_course_catalog_modules')->cascadeOnDelete();
                $table->string('academic_year', 9);
                $table->timestamp('completed_at');
                $this->audit($table);

                $table->unique(['tenant_id', 'student_career_id', 'course_module_id', 'academic_year'], 'uni_anvur_tenant_unique_uq');
            });
        }

        if (! Schema::hasTable('uni_anvur_survey_responses')) {
            // Anonymous by design: the answers never carry the student, only the course and the academic year.
            Schema::create('uni_anvur_survey_responses', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('course_module_id')->constrained('uni_course_catalog_modules')->cascadeOnDelete();
                $table->string('academic_year', 9);
                $table->json('answers');
                $this->audit($table);

                $table->index(['tenant_id', 'course_module_id', 'academic_year'], 'uni_anvur_resp_course_year_idx');
            });
        }

        if (! Schema::hasTable('uni_transcript_records')) {
            Schema::create('uni_transcript_records', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->foreignUuid('course_module_id')->constrained('uni_course_catalog_modules')->cascadeOnDelete();
                $table->foreignUuid('exam_session_id')->nullable()->constrained('uni_exam_sessions')->nullOnDelete();
                $table->unsignedSmallInteger('credits_cfu_ects');
                $table->decimal('grade_numeric', 5, 2);
                $table->string('grade_display', 10);
                $table->boolean('cum_laude')->default(false);
                $table->date('recorded_date');
                $table->string('origin', 30);
                $table->string('feq_verification_hash', 64)->nullable();
                $this->audit($table);

                $table->unique(['tenant_id', 'student_career_id', 'course_module_id'], 'uni_transcript_tenant_career_course_uq');
                $table->index(['tenant_id', 'student_career_id', 'recorded_date'], 'uni_transcript_tenant_career_date_idx');
            });
        }
    }

    private function graduation(): void
    {
        if (! Schema::hasTable('uni_erasmus_semp_agreements')) {
            Schema::create('uni_erasmus_semp_agreements', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->string('programme', 20);
                $table->string('host_institution_name', 190);
                $table->string('host_country', 2);
                $table->string('academic_year', 9);
                $table->unsignedTinyInteger('semester')->default(1);
                $table->string('status', 20)->default('draft');
                $table->json('ola_learning_agreement_json');
                $table->json('tor_transcript_json')->nullable();
                $table->json('ects_grade_conversion_table_json')->nullable();
                $table->text('rejection_reason')->nullable();
                $this->audit($table);

                $table->index(['tenant_id', 'student_career_id', 'status'], 'uni_mobility_tenant_career_status_idx');
            });
        }

        if (! Schema::hasTable('uni_thesis_graduations')) {
            Schema::create('uni_thesis_graduations', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->string('thesis_title', 255);
                $table->uuid('supervisor_teacher_id')->nullable();
                $table->string('co_supervisor_name', 160)->nullable();
                $table->string('status', 30)->default('requested');
                $table->decimal('plagiarism_similarity_score', 5, 2)->nullable();
                $table->timestamp('plagiarism_checked_at')->nullable();
                $table->string('pdfa_file_path', 255)->nullable();
                $table->string('pdfa_sha256', 64)->nullable();
                $table->timestamp('supervisor_approved_at')->nullable();
                $table->date('graduation_session_date')->nullable();
                $table->decimal('starting_weighted_base_110', 6, 2)->nullable();
                $table->decimal('commission_bonus_points', 5, 2)->nullable();
                $table->boolean('commission_laude')->default(false);
                $table->string('final_grade_display', 30)->nullable();
                $table->decimal('final_grade_numeric', 6, 2)->nullable();
                $table->string('virtual_stamp_duty_auth', 60)->nullable();
                $table->timestamp('minutes_closed_at')->nullable();
                $this->audit($table);

                $table->index(['tenant_id', 'student_career_id'], 'uni_thesis_tenant_career_idx');
                $table->index(['tenant_id', 'status', 'graduation_session_date'], 'uni_thesis_tenant_status_date_idx');
            });
        }

        if (! Schema::hasTable('uni_diploma_supplements')) {
            Schema::create('uni_diploma_supplements', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('thesis_graduation_id')->constrained('uni_thesis_graduations')->cascadeOnDelete();
                $table->foreignUuid('student_career_id')->constrained('uni_student_careers')->cascadeOnDelete();
                $table->string('primary_language', 2);
                $table->string('secondary_language', 2)->default('en');
                $table->json('structured_sections_1_to_8_json');
                $table->json('open_badge_jsonld');
                $table->string('verifiable_credential_hash', 64);
                $table->timestamp('issued_at');
                $this->audit($table);

                $table->unique(['tenant_id', 'thesis_graduation_id'], 'uni_supplement_tenant_thesis_uq');
                $table->index(['tenant_id', 'student_career_id'], 'uni_supplement_tenant_career_idx');
            });
        }
    }
};
