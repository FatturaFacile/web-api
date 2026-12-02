<?php

declare(strict_types=1);

use App\Models\User;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Str;
use Modules\PrivateSchoolManagement\Events\StudentAttendanceRecorded;
use Modules\PrivateSchoolManagement\Models\AcademicYear;
use Modules\PrivateSchoolManagement\Models\SchoolClass;
use Modules\PrivateSchoolManagement\Models\SchoolTuitionInstallment;
use Modules\PrivateSchoolManagement\Models\Student;
use Modules\PrivateSchoolManagement\Models\StudentEnrollmentContract;
use Modules\PrivateSchoolManagement\Models\StudentGuardian;
use Modules\PrivateSchoolManagement\Services\MinisterialExportService;

it('blocks teachers from accessing tuition contracts and installments', function (): void {
    $teacher = User::factory()->create(['tenant_id' => (string) Str::uuid()]);
    $teacher->assignRole('teacher');

    $this->actingAs($teacher)
        ->getJson('/api/v1/private-schools/enrollments')
        ->assertForbidden();

    $this->actingAs($teacher)
        ->getJson('/api/v1/private-schools/installments')
        ->assertForbidden();
});

it('dispatches parent notification event on student absence', function (): void {
    Event::fake([StudentAttendanceRecorded::class]);

    $tenantId = (string) Str::uuid();
    $admin = User::factory()->create(['tenant_id' => $tenantId]);
    $admin->assignRole('school_admin');

    $year = AcademicYear::create([
        'tenant_id' => $tenantId,
        'code' => '2026-2027',
        'name' => '2026/2027',
        'start_date' => '2026-09-01',
        'end_date' => '2027-06-30',
        'is_active' => true,
    ]);

    $class = SchoolClass::create([
        'tenant_id' => $tenantId,
        'academic_year_id' => $year->id,
        'code' => '1A',
        'name' => '1A',
        'school_level' => 'primary',
    ]);

    $student = Student::create([
        'tenant_id' => $tenantId,
        'student_code' => 'STU-100',
        'first_name' => 'Luca',
        'last_name' => 'Rossi',
        'birth_date' => '2016-05-10',
    ]);

    $this->actingAs($admin)
        ->postJson('/api/v1/private-schools/register/attendance', [
            'student_id' => $student->id,
            'class_id' => $class->id,
            'attendance_date' => '2026-10-12',
            'status' => 'absent',
        ])
        ->assertCreated();

    Event::assertDispatched(StudentAttendanceRecorded::class);
});

it('generates cash-basis Ade 730 export respecting opt-out and fiscal code validation', function (): void {
    $tenantId = (string) Str::uuid();
    $year = AcademicYear::create([
        'tenant_id' => $tenantId,
        'code' => '2026-2027',
        'name' => '2026/2027',
        'start_date' => '2026-09-01',
        'end_date' => '2027-06-30',
    ]);
    $class = SchoolClass::create([
        'tenant_id' => $tenantId,
        'academic_year_id' => $year->id,
        'code' => '2A',
        'name' => '2A',
        'school_level' => 'primary',
    ]);
    $student = Student::create([
        'tenant_id' => $tenantId,
        'student_code' => 'STU-200',
        'first_name' => 'Giulia',
        'last_name' => 'Bianchi',
        'birth_date' => '2015-03-20',
        'fiscal_code' => 'BNCGLI15C60F205X',
    ]);
    $guardian = StudentGuardian::create([
        'tenant_id' => $tenantId,
        'student_id' => $student->id,
        'first_name' => 'Paolo',
        'last_name' => 'Bianchi',
        'fiscal_code' => 'BNCPLA80A01F205Z',
        'tax_730_opt_out' => false,
    ]);
    $contract = StudentEnrollmentContract::create([
        'tenant_id' => $tenantId,
        'academic_year_id' => $year->id,
        'student_id' => $student->id,
        'class_id' => $class->id,
        'contract_number' => 'ENR-200',
        'school_level' => 'primary',
        'fiscal_regime' => 'IT',
    ]);

    SchoolTuitionInstallment::create([
        'tenant_id' => $tenantId,
        'contract_id' => $contract->id,
        'guardian_id' => $guardian->id,
        'installment_number' => 1,
        'due_date' => '2026-09-10',
        'amount_cents' => 100000,
        'paid_amount_cents' => 100000,
        'status' => 'paid',
        'paid_at' => '2026-09-12 10:00:00',
        'is_eligible_730' => true,
    ]);

    $exportService = new MinisterialExportService;
    $export = $exportService->generateAde730Export($tenantId, 2026);

    expect($export->record_count)->toBe(1);
    expect($export->total_amount_cents)->toBe(100000);
    expect($export->content_payload)->toContain('BNCPLA80A01F205Z');
});
