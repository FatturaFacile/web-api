<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('school_academic_years')) {
            Schema::create('school_academic_years', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->string('code', 32);
                $table->string('name', 120);
                $table->date('start_date');
                $table->date('end_date');
                $table->boolean('is_active')->default(false);
                $table->string('grading_system', 32)->default('it_decimal');
                $table->timestamps();
                $table->unique(['tenant_id', 'code']);
            });
        }

        if (! Schema::hasTable('school_classes')) {
            Schema::create('school_classes', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('academic_year_id')->index();
                $table->string('code', 32);
                $table->string('name', 120);
                $table->string('school_level', 48);
                $table->string('section', 16)->nullable();
                $table->string('track_code', 32)->nullable();
                $table->unsignedInteger('capacity')->default(25);
                $table->uuid('homeroom_teacher_id')->nullable()->index();
                $table->timestamps();
                $table->unique(['tenant_id', 'academic_year_id', 'code']);
            });
        }

        if (! Schema::hasTable('school_subjects')) {
            Schema::create('school_subjects', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->string('code', 32);
                $table->string('name', 120);
                $table->string('school_level', 48);
                $table->decimal('default_weight', 5, 2)->default(1.00);
                $table->boolean('is_mandatory')->default(true);
                $table->timestamps();
                $table->unique(['tenant_id', 'code']);
            });
        }

        if (! Schema::hasTable('school_teacher_assignments')) {
            Schema::create('school_teacher_assignments', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('academic_year_id')->index();
                $table->uuid('class_id')->index();
                $table->uuid('subject_id')->index();
                $table->uuid('teacher_id')->index();
                $table->unsignedInteger('weekly_hours')->default(2);
                $table->boolean('is_council_member')->default(true);
                $table->timestamps();
                $table->unique(['tenant_id', 'academic_year_id', 'class_id', 'subject_id', 'teacher_id'], 'school_teacher_assign_unique');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('school_teacher_assignments');
        Schema::dropIfExists('school_subjects');
        Schema::dropIfExists('school_classes');
        Schema::dropIfExists('school_academic_years');
    }
};
