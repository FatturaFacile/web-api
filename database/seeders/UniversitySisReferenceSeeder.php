<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Seeder;
use Modules\UniversitySis\Application\Handlers\CareerHandler;
use Modules\UniversitySis\Application\Handlers\CurriculumHandler;
use Modules\UniversitySis\Application\Handlers\ExamHandler;
use Modules\UniversitySis\Application\Handlers\StudyPlanHandler;
use Modules\UniversitySis\Application\Handlers\TuitionHandler;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\PaymentStatus;
use Modules\UniversitySis\Domain\Enums\TranscriptOrigin;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\DegreeProgram;
use Modules\UniversitySis\Models\StudentCareer;

/**
 * Demo data of the university student information system (Mod 400), for every existing company that has no degree program yet: an Italian cohort of the
 * L-8 Ingegneria Informatica degree (180 CFU, 18-30 scale, ISEE-U fees with PagoPA notices, prerequisite chains such as Analisi Matematica I -> II) with
 * students in the admission ranking, in course with a booklet and approved plan, and with an overdue installment; and a Swiss cohort of the BSc in Informatik
 * (SUPSI / ZHAW, 180 ECTS, 1.0-6.0 scale, semester fees with QR references and a CIU/FHV contribution billed to the canton of Zurich) with open exam
 * sessions. The UI texts come from FrontendTranslationSeeder. Idempotent. Not part of TestingSeeder.
 */
final class UniversitySisReferenceSeeder extends Seeder
{
    private const string IT_YEAR = '2025/2026';

    public function run(): void
    {
        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant());
        }
    }

    private function seedTenant(): void
    {
        if (DegreeProgram::query()->exists()) {
            return;
        }

        $this->italianCohort();
        $this->swissCohort();
    }

    private function italianCohort(): void
    {
        $curriculum = app(CurriculumHandler::class);
        $program = $curriculum->createProgram([
            'code' => 'L8-ING-INF', 'name' => 'Ingegneria Informatica', 'level' => 'bachelor', 'jurisdiction' => 'IT', 'ministerial_class' => 'L-8', 'academic_year_cohort' => self::IT_YEAR,
            'required_credits_cfu_ects' => 180, 'standard_duration_years' => 3, 'degree_scale' => 'IT_30_110', 'creditor_fiscal_code' => '80012345678',
            'graduation_formula' => ['worst_cfu_drop' => 0, 'in_course_bonus' => 2.0, 'final_exam_credits' => 6],
            'credit_rules' => [
                ['category' => 'TAF_A', 'min' => 36, 'max' => 60], ['category' => 'TAF_B', 'min' => 45, 'max' => null], ['category' => 'TAF_C', 'min' => 18, 'max' => null],
                ['category' => 'TAF_D', 'min' => 12, 'max' => 18], ['category' => 'TAF_E', 'min' => 9, 'max' => null], ['category' => 'TAF_F', 'min' => 3, 'max' => 6],
            ],
        ], null);

        $rows = [
            ['MAT01', 'Analisi Matematica I', 'MAT/05', 12, 1, 1, 'TAF_A', true], ['MAT02', 'Analisi Matematica II', 'MAT/05', 9, 2, 1, 'TAF_A', true],
            ['GEO01', 'Geometria e Algebra Lineare', 'MAT/03', 9, 1, 1, 'TAF_A', true], ['FIS01', 'Fisica Generale I', 'FIS/01', 9, 1, 2, 'TAF_A', true],
            ['MAT04', 'Calcolo Numerico', 'MAT/08', 6, 2, 2, 'TAF_A', true], ['INF01', 'Fondamenti di Informatica', 'ING-INF/05', 12, 1, 1, 'TAF_B', true],
            ['INF02', 'Programmazione ad Oggetti', 'ING-INF/05', 9, 1, 2, 'TAF_B', true], ['INF03', 'Algoritmi e Strutture Dati', 'ING-INF/05', 12, 2, 1, 'TAF_B', true],
            ['INF04', 'Architettura degli Elaboratori', 'ING-INF/05', 9, 2, 1, 'TAF_B', true], ['INF05', 'Basi di Dati', 'ING-INF/05', 9, 2, 2, 'TAF_B', true],
            ['INF06', 'Sistemi Operativi', 'ING-INF/05', 9, 2, 2, 'TAF_B', true], ['INF07', 'Reti di Calcolatori', 'ING-INF/05', 9, 3, 1, 'TAF_B', true],
            ['INF08', 'Ingegneria del Software', 'ING-INF/05', 9, 3, 1, 'TAF_B', true], ['INF11', 'Sistemi Embedded', 'ING-INF/05', 6, 3, 1, 'TAF_B', true],
            ['MAT03', 'Probabilità e Statistica', 'MAT/06', 6, 2, 2, 'TAF_C', true], ['FIS02', 'Fisica Generale II', 'FIS/01', 6, 2, 2, 'TAF_C', true],
            ['ELE01', 'Elettronica Digitale', 'ING-INF/01', 9, 2, 2, 'TAF_C', true], ['ECO01', 'Economia e Organizzazione Aziendale', 'ING-IND/35', 6, 3, 1, 'TAF_C', true],
            ['INF09', 'Sicurezza Informatica', 'ING-INF/05', 6, 3, 2, 'TAF_D', false], ['INF10', 'Intelligenza Artificiale', 'ING-INF/05', 6, 3, 2, 'TAF_D', false],
            ['LIN01', 'Lingua Inglese B2', 'L-LIN/12', 3, 1, 2, 'TAF_E', true], ['FIN01', 'Prova Finale', null, 6, 3, 2, 'TAF_E', true], ['TIR01', 'Tirocinio', null, 3, 3, 2, 'TAF_F', true],
        ];
        $courses = $this->courses($program, $rows, 25);

        foreach ([
            ['MAT02', 'MAT01', 'blocking_pass'], ['INF02', 'INF01', 'blocking_pass'], ['INF03', 'INF02', 'blocking_pass'], ['INF03', 'MAT01', 'attendance_only'],
            ['INF05', 'INF03', 'attendance_only'], ['INF06', 'INF04', 'blocking_pass'], ['INF07', 'INF06', 'attendance_only'], ['INF08', 'INF05', 'blocking_pass'], ['FIS02', 'FIS01', 'blocking_pass'],
        ] as [$course, $prerequisite, $rule]) {
            $curriculum->savePrerequisite(['course_module_id' => $courses[$course]->id, 'prerequisite_course_module_id' => $courses[$prerequisite]->id, 'rule_type' => $rule], null);
        }

        $careers = app(CareerHandler::class);
        $active = $this->student($program, ['first_name' => 'Giulia', 'last_name' => 'Bianchi', 'birth_date' => '2006-03-14', 'fiscal_code' => 'BNCGLI06C54F205X', 'cohort_year' => 2025, 'admission_score' => 87.5, 'isee_u_value' => 18500, 'isee_u_protocol_inps' => 'INPS-ISEE-2025-0001234']);
        $arrears = $this->student($program, ['first_name' => 'Marco', 'last_name' => 'Rossi', 'birth_date' => '2006-07-02', 'fiscal_code' => 'RSSMRC06L02H501Y', 'cohort_year' => 2025, 'admission_score' => 79.0, 'isee_u_value' => 46000]);
        $this->student($program, ['first_name' => 'Elena', 'last_name' => 'Verdi', 'birth_date' => '2007-01-20', 'fiscal_code' => 'VRDLNE07A60L219Z', 'cohort_year' => 2025, 'admission_score' => 72.5, 'isee_u_value' => 31000]);
        $careers->rankAdmissions($program->id, 2025, 2);
        $active = $careers->matriculate($active->id);
        $arrears = $careers->matriculate($arrears->id);

        $transcript = app(TranscriptService::class);

        foreach ([['MAT01', 28, false], ['GEO01', 30, true], ['INF01', 27, false], ['FIS01', 24, false]] as [$code, $grade, $laude]) {
            $transcript->record($active, $courses[$code], (float) $grade, $laude, TranscriptOrigin::ExamMinutes, CarbonImmutable::parse('2026-02-10'));
        }

        $transcript->recompute($active);
        $plans = app(StudyPlanHandler::class);
        $plan = $plans->save($active->id, ['academic_year' => self::IT_YEAR, 'course_ids' => array_map(static fn (CourseModule $c): string => $c->id, array_values($courses))], null, null);
        $plans->submit($plan->id);
        $plans->approve($plan->id, null);

        $tuition = app(TuitionHandler::class);
        foreach ($tuition->assess($active->id, ['academic_year' => self::IT_YEAR, 'study_year' => 1], null) as $fee) {
            $tuition->markPaid($fee->id, CarbonImmutable::parse('2025-10-01'));
        }

        $fees = $tuition->assess($arrears->id, ['academic_year' => self::IT_YEAR, 'study_year' => 1], null);

        foreach ($fees->where('installment_number', 1) as $fee) {
            $fee->forceFill(['payment_status' => PaymentStatus::Overdue])->save();
        }

        $exams = app(ExamHandler::class);
        $exams->createSession(['course_module_id' => $courses['MAT02']->id, 'academic_year' => self::IT_YEAR, 'session_name' => 'Appello estivo', 'exam_date' => CarbonImmutable::now()->addMonths(2)->toDateTimeString(), 'room' => 'Aula Magna', 'commission_members' => [['name' => 'Prof. Anna Neri', 'role' => 'president'], ['name' => 'Prof. Luca Gallo', 'role' => 'member']]], null);
        $exams->createSession(['course_module_id' => $courses['INF03']->id, 'academic_year' => self::IT_YEAR, 'session_name' => 'Appello estivo', 'exam_date' => CarbonImmutable::now()->addMonths(2)->addDays(3)->toDateTimeString(), 'room' => 'Lab 2'], null);
    }

    private function swissCohort(): void
    {
        $curriculum = app(CurriculumHandler::class);
        $program = $curriculum->createProgram([
            'code' => 'BSC-INF', 'name' => 'BSc in Informatik (SUPSI / ZHAW)', 'level' => 'bachelor', 'jurisdiction' => 'CH', 'sius_federal_code' => 'FH-BSC-INF', 'academic_year_cohort' => self::IT_YEAR,
            'required_credits_cfu_ects' => 180, 'standard_duration_years' => 3, 'degree_scale' => 'CH_1_6', 'field_group' => 'engineering', 'host_canton' => 'TI',
            'graduation_formula' => ['thesis_weight_ch' => 0.2, 'ch_rounding_step' => 0.25],
            'credit_rules' => [['category' => 'CORE', 'min' => 90, 'max' => null], ['category' => 'MAJOR', 'min' => 45, 'max' => null], ['category' => 'ELECTIVE', 'min' => 12, 'max' => 30]],
        ], null);
        $rows = [
            ['MAT1', 'Mathematik 1', null, 9, 1, 1, 'CORE', true], ['MAT2', 'Mathematik 2', null, 9, 1, 2, 'CORE', true], ['PRG1', 'Programmieren 1', null, 9, 1, 1, 'CORE', true],
            ['PRG2', 'Programmieren 2', null, 9, 1, 2, 'CORE', true], ['DSA', 'Datenstrukturen und Algorithmen', null, 9, 2, 1, 'CORE', true], ['DB', 'Datenbanken', null, 6, 2, 1, 'CORE', true],
            ['OS', 'Betriebssysteme', null, 6, 2, 2, 'CORE', true], ['NET', 'Computernetze', null, 6, 2, 2, 'CORE', true], ['SWE', 'Software Engineering', null, 9, 3, 1, 'CORE', true],
            ['STA', 'Wahrscheinlichkeit und Statistik', null, 6, 2, 1, 'CORE', true], ['DIS', 'Diskrete Mathematik', null, 6, 1, 2, 'CORE', true], ['TCS', 'Theoretische Informatik', null, 6, 2, 2, 'CORE', true],
            ['DS', 'Verteilte Systeme', null, 9, 3, 1, 'MAJOR', true], ['ML', 'Maschinelles Lernen', null, 9, 3, 1, 'MAJOR', true], ['SEC', 'IT-Sicherheit', null, 9, 3, 2, 'MAJOR', false],
            ['CLD', 'Cloud Computing', null, 6, 3, 2, 'MAJOR', false], ['MOB', 'Mobile Computing', null, 6, 3, 2, 'MAJOR', false], ['EMB', 'Embedded Systems', null, 9, 3, 1, 'MAJOR', false],
            ['CGR', 'Computergrafik', null, 6, 3, 2, 'MAJOR', false], ['BAT', 'Bachelorarbeit', null, 12, 3, 2, 'MAJOR', true], ['ECO', 'Wirtschaft und Recht', null, 6, 2, 1, 'ELECTIVE', false],
            ['DTH', 'Design Thinking', null, 6, 2, 2, 'ELECTIVE', false], ['COM', 'Kommunikation und Präsentation', null, 6, 1, 1, 'ELECTIVE', false], ['ENG', 'Technical English', null, 6, 1, 2, 'ELECTIVE', false],
        ];
        $courses = $this->courses($program, $rows, 30);

        foreach ([['MAT2', 'MAT1', 'blocking_pass'], ['PRG2', 'PRG1', 'blocking_pass'], ['DSA', 'PRG2', 'blocking_pass'], ['DB', 'PRG2', 'attendance_only'], ['SWE', 'DB', 'blocking_pass'], ['ML', 'STA', 'blocking_pass']] as [$course, $prerequisite, $rule]) {
            $curriculum->savePrerequisite(['course_module_id' => $courses[$course]->id, 'prerequisite_course_module_id' => $courses[$prerequisite]->id, 'rule_type' => $rule], null);
        }

        $careers = app(CareerHandler::class);
        $zurich = $this->student($program, ['first_name' => 'Lena', 'last_name' => 'Keller', 'birth_date' => '2005-11-08', 'cohort_year' => 2025, 'admission_score' => 5.1, 'tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'ZH', 'sius_federal_id_ch' => '756.1234.5678.97']);
        $ticino = $this->student($program, ['first_name' => 'Luca', 'last_name' => 'Ferrari', 'birth_date' => '2005-05-23', 'cohort_year' => 2025, 'admission_score' => 4.8, 'tax_domicile_country' => 'CH', 'swiss_canton_of_origin' => 'TI']);
        $careers->rankAdmissions($program->id, 2025, 5);
        $zurich = $careers->matriculate($zurich->id);
        $ticino = $careers->matriculate($ticino->id);
        $transcript = app(TranscriptService::class);

        foreach ([['MAT1', 5.5], ['PRG1', 6.0], ['PRG2', 5.25]] as [$code, $grade]) {
            $transcript->record($zurich, $courses[$code], $grade, false, TranscriptOrigin::ExamMinutes, CarbonImmutable::parse('2026-02-12'));
        }

        $transcript->recompute($zurich);
        $tuition = app(TuitionHandler::class);
        $tuition->assess($zurich->id, ['academic_year' => self::IT_YEAR], null);
        $tuition->assess($ticino->id, ['academic_year' => self::IT_YEAR], null);
        app(ExamHandler::class)->createSession(['course_module_id' => $courses['MAT2']->id, 'academic_year' => self::IT_YEAR, 'session_name' => 'Sommerprüfung', 'exam_date' => CarbonImmutable::now()->addMonths(2)->toDateTimeString(), 'room' => 'B 1.04'], null);
    }

    /**
     * @param  list<array{0: string, 1: string, 2: string|null, 3: int, 4: int, 5: int, 6: string, 7: bool}>  $rows
     * @return array<string, CourseModule>
     */
    private function courses(DegreeProgram $program, array $rows, int $hoursPerCredit): array
    {
        $curriculum = app(CurriculumHandler::class);
        $courses = [];

        foreach ($rows as [$code, $name, $ssd, $credits, $year, $semester, $category, $mandatory]) {
            $courses[$code] = $curriculum->createCourse([
                'degree_program_id' => $program->id, 'code' => $code, 'name' => $name, 'ssd' => $ssd, 'cfu_ects' => $credits, 'workload_hours' => $credits * $hoursPerCredit,
                'academic_year' => $year, 'semester' => $semester, 'taf_or_category' => $category, 'is_mandatory' => $mandatory,
            ], null);
        }

        return $courses;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function student(DegreeProgram $program, array $data): StudentCareer
    {
        return app(CareerHandler::class)->preEnroll($data + ['degree_program_id' => $program->id, 'tax_domicile_country' => 'IT'], null);
    }
}
