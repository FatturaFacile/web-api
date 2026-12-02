<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Database\Seeders;

use Carbon\CarbonImmutable;
use Illuminate\Database\Seeder;
use Illuminate\Support\Str;
use Modules\PrivateSchoolManagement\Models\AcademicYear;
use Modules\PrivateSchoolManagement\Models\SchoolClass;
use Modules\PrivateSchoolManagement\Models\SchoolSubject;
use Modules\PrivateSchoolManagement\Models\Student;
use Modules\PrivateSchoolManagement\Models\StudentEnrollmentContract;
use Modules\PrivateSchoolManagement\Models\StudentGuardian;
use Modules\PrivateSchoolManagement\Services\TuitionCalculationService;

class PrivateSchoolDemoSeeder extends Seeder
{
    public function run(): void
    {
        $tenantId = (string) Str::uuid();

        $year = AcademicYear::create([
            'tenant_id' => $tenantId,
            'code' => '2026-2027',
            'name' => 'Academic Year 2026/2027 (Swiss-Italian Bilingual)',
            'start_date' => '2026-09-01',
            'end_date' => '2027-06-30',
            'is_active' => true,
            'grading_system' => 'it_decimal',
        ]);

        $class = SchoolClass::create([
            'tenant_id' => $tenantId,
            'academic_year_id' => $year->id,
            'code' => '3A-LIC',
            'name' => '3A Liceo Linguistico Bilingue',
            'school_level' => 'upper_secondary',
            'section' => 'A',
            'track_code' => 'LI04',
            'capacity' => 24,
        ]);

        SchoolSubject::create([
            'tenant_id' => $tenantId,
            'code' => 'MAT',
            'name' => 'Mathematics',
            'school_level' => 'upper_secondary',
            'default_weight' => 1.0,
            'is_mandatory' => true,
        ]);

        $student = Student::create([
            'tenant_id' => $tenantId,
            'student_code' => 'STU-2026-001',
            'first_name' => 'Sofia',
            'last_name' => 'Bernasconi',
            'birth_date' => '2010-04-15',
            'fiscal_code' => 'BRNSFO10D55E514K',
            'nationality' => 'CH',
        ]);

        $guardian = StudentGuardian::create([
            'tenant_id' => $tenantId,
            'student_id' => $student->id,
            'first_name' => 'Marco',
            'last_name' => 'Bernasconi',
            'relationship' => 'father',
            'email' => 'marco.bernasconi@example.ch',
            'fiscal_code' => 'BRNMRC78A12E514W',
            'payer_allocation_percent' => 100.0,
            'is_primary_payer' => true,
        ]);

        $tuitionService = new TuitionCalculationService;
        $netTotal = $tuitionService->calculateNetAnnualTotalCents(1200000, 120000, 0, 0, 80000);

        $contract = StudentEnrollmentContract::create([
            'tenant_id' => $tenantId,
            'academic_year_id' => $year->id,
            'student_id' => $student->id,
            'class_id' => $class->id,
            'contract_number' => 'ENR-2026-0001',
            'school_level' => 'upper_secondary',
            'status' => 'active',
            'annual_tuition_cents' => 1200000,
            'sibling_discount_cents' => 120000,
            'scholarship_cents' => 0,
            'boarding_package_cents' => 0,
            'optional_services_cents' => 80000,
            'net_annual_total_cents' => $netTotal,
            'installment_count' => 10,
            'fiscal_regime' => 'IT',
        ]);

        $tuitionService->generateInstallments($contract, [$guardian], CarbonImmutable::parse('2026-09-10'), 'sepa_sdd');
    }
}
