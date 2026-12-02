<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('school_class_lessons')) {
            Schema::create('school_class_lessons', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('academic_year_id')->index();
                $table->uuid('class_id')->index();
                $table->uuid('subject_id')->index();
                $table->uuid('teacher_id')->index();
                $table->date('lesson_date');
                $table->unsignedInteger('hour_slot')->default(1);
                $table->text('topic_covered');
                $table->text('homework_assigned')->nullable();
                $table->text('disciplinary_notes')->nullable();
                $table->timestamp('signed_at')->nullable();
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_attendance_logs')) {
            Schema::create('school_attendance_logs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('lesson_id')->nullable()->index();
                $table->uuid('student_id')->index();
                $table->uuid('class_id')->index();
                $table->date('attendance_date');
                $table->string('status', 24)->default('present');
                $table->timestamp('recorded_at');
                $table->timestamp('parent_notified_at')->nullable();
                $table->string('justification_reason', 64)->nullable();
                $table->text('justification_notes')->nullable();
                $table->string('justification_status', 24)->default('none');
                $table->uuid('justified_by_guardian_id')->nullable();
                $table->uuid('reviewed_by_teacher_id')->nullable();
                $table->timestamp('reviewed_at')->nullable();
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_student_grades')) {
            Schema::create('school_student_grades', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('academic_year_id')->index();
                $table->uuid('student_id')->index();
                $table->uuid('class_id')->index();
                $table->uuid('subject_id')->index();
                $table->uuid('teacher_id')->index();
                $table->string('term_period', 32)->default('term_1');
                $table->string('grading_system', 32)->default('it_decimal');
                $table->string('raw_value', 16);
                $table->decimal('numeric_score', 6, 2);
                $table->decimal('weight', 5, 2)->default(1.00);
                $table->string('category', 32)->default('written');
                $table->text('notes')->nullable();
                $table->timestamp('graded_at');
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_conference_slots')) {
            Schema::create('school_conference_slots', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('academic_year_id')->index();
                $table->uuid('teacher_id')->index();
                $table->date('slot_date');
                $table->string('start_time', 10);
                $table->string('end_time', 10);
                $table->unsignedInteger('max_bookings')->default(1);
                $table->string('location_or_link', 255)->nullable();
                $table->string('status', 24)->default('available');
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_conference_bookings')) {
            Schema::create('school_conference_bookings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('slot_id')->index();
                $table->uuid('student_id')->index();
                $table->uuid('guardian_id')->index();
                $table->string('status', 24)->default('confirmed');
                $table->text('notes')->nullable();
                $table->timestamp('booked_at');
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_report_cards')) {
            Schema::create('school_report_cards', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('academic_year_id')->index();
                $table->uuid('student_id')->index();
                $table->uuid('class_id')->index();
                $table->string('term_period', 32)->default('final');
                $table->string('status', 32)->default('draft');
                $table->decimal('conduct_grade', 4, 2)->nullable();
                $table->unsignedInteger('school_credits')->nullable();
                $table->text('global_evaluation')->nullable();
                $table->string('outcome', 32)->default('promoted');
                $table->string('principal_signature_hash', 128)->nullable();
                $table->uuid('signed_by_principal_id')->nullable();
                $table->timestamp('signed_at')->nullable();
                $table->timestamp('published_at')->nullable();
                $table->timestamp('family_read_at')->nullable();
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_report_card_subjects')) {
            Schema::create('school_report_card_subjects', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('report_card_id')->index();
                $table->uuid('subject_id')->index();
                $table->decimal('proposed_mark', 5, 2)->nullable();
                $table->decimal('ratified_mark', 5, 2)->nullable();
                $table->text('teacher_notes')->nullable();
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('school_ministerial_exports')) {
            Schema::create('school_ministerial_exports', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('academic_year_id')->nullable()->index();
                $table->string('export_type', 48);
                $table->string('format', 16)->default('csv');
                $table->unsignedInteger('tax_year')->nullable();
                $table->unsignedInteger('record_count')->default(0);
                $table->bigInteger('total_amount_cents')->default(0);
                $table->text('validation_warnings_json')->nullable();
                $table->string('file_name', 160);
                $table->longText('content_payload');
                $table->uuid('generated_by')->nullable();
                $table->timestamp('generated_at');
                $table->timestamps();
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('school_ministerial_exports');
        Schema::dropIfExists('school_report_card_subjects');
        Schema::dropIfExists('school_report_cards');
        Schema::dropIfExists('school_conference_bookings');
        Schema::dropIfExists('school_conference_slots');
        Schema::dropIfExists('school_student_grades');
        Schema::dropIfExists('school_attendance_logs');
        Schema::dropIfExists('school_class_lessons');
    }
};
