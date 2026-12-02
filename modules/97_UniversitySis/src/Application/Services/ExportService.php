<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Services;

use Illuminate\Support\Collection;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\ExportKind;
use Modules\UniversitySis\Domain\Enums\FeeComponent;
use Modules\UniversitySis\Domain\Enums\Jurisdiction;
use Modules\UniversitySis\Domain\Enums\PaymentStatus;
use Modules\UniversitySis\Domain\Enums\TuitionRegime;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\InstitutionalExportBuilder;
use Modules\UniversitySis\Models\DegreeProgram;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\TuitionFee;

/**
 * One-click institutional exports of the registrar office: ANS-MUR national student registry, Agenzia delle Entrate 730 precompilato university expenses,
 * SIUS / SHIS (UST-BFS) federal statistics and the CIU / FHV intercantonal invoice. The 730 export marks the reported payments so they are never sent twice.
 */
final class ExportService
{
    public function __construct(private readonly InstitutionalExportBuilder $builder) {}

    /**
     * @param  array<string, mixed>  $params  academic_year, tax_year, institution_code, include_reported
     * @return array{kind: string, files: list<array{filename: string, mime: string, content: string}>, summary: array<string, mixed>}
     */
    public function export(ExportKind $kind, array $params): array
    {
        return match ($kind) {
            ExportKind::AnsMur => $this->ansMur((string) $params['academic_year'], $this->institutionCode($params)),
            ExportKind::Precompilato730 => $this->precompilato((int) $params['tax_year'], (bool) ($params['include_reported'] ?? false)),
            ExportKind::SiusShis => $this->sius((string) $params['academic_year'], $this->institutionCode($params)),
            ExportKind::CiuInvoice => $this->ciu((string) $params['academic_year']),
        };
    }

    /**
     * @return array{kind: string, files: list<array{filename: string, mime: string, content: string}>, summary: array<string, mixed>}
     */
    private function ansMur(string $year, string $institution): array
    {
        $students = $this->students(Jurisdiction::It, $year);
        $rows = $students->map(fn (StudentCareer $c): array => $this->studentRow($c, $year))->values()->all();

        return [
            'kind' => ExportKind::AnsMur->value,
            'files' => [['filename' => 'ans-mur-'.str_replace('/', '-', $year).'.xml', 'mime' => 'application/xml', 'content' => $this->builder->ansMurXml($institution, $year, $rows)]],
            'summary' => ['students' => count($rows), 'academic_year' => $year],
        ];
    }

    /**
     * @return array{kind: string, files: list<array{filename: string, mime: string, content: string}>, summary: array<string, mixed>}
     */
    private function precompilato(int $taxYear, bool $includeReported): array
    {
        $fiscalCode = DegreeProgram::query()->where('jurisdiction', Jurisdiction::It->value)->whereNotNull('creditor_fiscal_code')->value('creditor_fiscal_code');

        if ($fiscalCode === null) {
            throw UniversitySisException::because('creditor_fiscal_code_missing');
        }

        $fees = TuitionFee::query()->where('regime', TuitionRegime::ItIseeU->value)->where('payment_status', PaymentStatus::Paid->value)
            ->whereIn('component', [FeeComponent::Tuition->value, FeeComponent::RegionalTax->value])
            ->whereBetween('paid_at', [$taxYear.'-01-01 00:00:00', $taxYear.'-12-31 23:59:59'])
            ->when(! $includeReported, static fn ($q) => $q->whereNull('reported_to_730_precompilato_at'))->get();
        $careers = StudentCareer::query()->whereIn('id', $fees->pluck('student_career_id')->unique())->get()->keyBy('id');
        $payments = [];
        $missing = 0;
        $included = [];

        foreach ($fees as $fee) {
            $code = $careers->get($fee->student_career_id)?->fiscal_code;

            if ($code === null || $code === '') {
                $missing++;

                continue;
            }

            $payments[] = ['student_fiscal_code' => $code, 'payer_fiscal_code' => null, 'iuv' => $fee->pagopa_iuv_reference, 'paid_on' => $fee->paid_at?->toDateString() ?? '', 'amount' => (float) $fee->amount, 'component' => $fee->component->value];
            $included[] = $fee->id;
        }

        $result = $this->builder->precompilato730((string) $fiscalCode, $taxYear, $payments);
        TuitionFee::query()->whereIn('id', $included)->update(['reported_to_730_precompilato_at' => now()]);

        return [
            'kind' => ExportKind::Precompilato730->value,
            'files' => [
                ['filename' => 'precompilato-730-'.$taxYear.'.xml', 'mime' => 'application/xml', 'content' => $result['xml']],
                ['filename' => 'precompilato-730-'.$taxYear.'.csv', 'mime' => 'text/csv', 'content' => $result['csv']],
            ],
            'summary' => ['rows' => $result['rows'], 'total' => $result['total'], 'skipped_missing_fiscal_code' => $missing, 'tax_year' => $taxYear],
        ];
    }

    /**
     * @return array{kind: string, files: list<array{filename: string, mime: string, content: string}>, summary: array<string, mixed>}
     */
    private function sius(string $year, string $institution): array
    {
        $students = $this->students(Jurisdiction::Ch, $year);
        $programs = DegreeProgram::query()->whereIn('id', $students->pluck('degree_program_id')->unique())->get()->keyBy('id');
        $rows = $students->map(static fn (StudentCareer $c): array => [
            'federal_id' => $c->sius_federal_id_ch,
            'matricola' => $c->matricola_number,
            'birth_date' => $c->birth_date?->toDateString(),
            'program_code' => $programs->get($c->degree_program_id)?->code,
            'sius_code' => $programs->get($c->degree_program_id)?->sius_federal_code,
            'level' => $programs->get($c->degree_program_id)?->level->value,
            'cohort_year' => $c->cohort_year,
            'status' => $c->enrollment_status->value,
            'credits' => $c->earned_credits_cfu_ects,
            'canton_of_origin' => $c->swiss_canton_of_origin,
            'domicile_country' => $c->tax_domicile_country,
        ])->values()->all();

        return [
            'kind' => ExportKind::SiusShis->value,
            'files' => [['filename' => 'sius-shis-'.str_replace('/', '-', $year).'.csv', 'mime' => 'text/csv', 'content' => $this->builder->siusShisCsv($institution, $year, $rows)]],
            'summary' => ['students' => count($rows), 'academic_year' => $year],
        ];
    }

    /**
     * @return array{kind: string, files: list<array{filename: string, mime: string, content: string}>, summary: array<string, mixed>}
     */
    private function ciu(string $year): array
    {
        $fees = TuitionFee::query()->where('component', FeeComponent::CiuContribution->value)->where('academic_year', $year)->whereNotNull('intercantonal_debtor_canton')->get();
        $careers = StudentCareer::query()->whereIn('id', $fees->pluck('student_career_id'))->get()->keyBy('id');
        $programs = DegreeProgram::query()->whereIn('id', $careers->pluck('degree_program_id')->unique())->get()->keyBy('id');
        $lines = [];

        foreach ($fees as $fee) {
            $career = $careers->get($fee->student_career_id);

            if ($career === null) {
                continue;
            }

            $program = $programs->get($career->degree_program_id);
            $lines[] = [
                'canton' => (string) $fee->intercantonal_debtor_canton,
                'matricola' => (string) $career->matricola_number,
                'student' => trim($career->last_name.' '.$career->first_name),
                'program' => (string) $program?->code,
                'field_group' => (string) ($program->field_group ?? config('university_sis.tuition.ch.default_field_group')),
                'amount' => (float) $fee->intercantonal_ciu_contribution_amount,
            ];
        }

        $invoice = $this->builder->ciuInvoice($year, $lines);

        return [
            'kind' => ExportKind::CiuInvoice->value,
            'files' => [['filename' => 'ciu-invoice-'.str_replace('/', '-', $year).'.json', 'mime' => 'application/json', 'content' => (string) json_encode($invoice, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE)]],
            'summary' => ['cantons' => count($invoice['invoices']), 'total' => $invoice['total'], 'academic_year' => $year],
        ];
    }

    /**
     * @return Collection<int, StudentCareer>
     */
    private function students(Jurisdiction $jurisdiction, string $year): Collection
    {
        $programIds = DegreeProgram::query()->where('jurisdiction', $jurisdiction->value)->pluck('id');

        return StudentCareer::query()->whereIn('degree_program_id', $programIds)
            ->whereNotIn('enrollment_status', [EnrollmentStatus::PreEnrolled->value, EnrollmentStatus::AdmissionRanked->value, EnrollmentStatus::Withdrawn->value])
            ->where('cohort_year', '<=', (int) explode('/', $year)[0])->orderBy('last_name')->orderBy('first_name')->get();
    }

    /**
     * @return array<string, mixed>
     */
    private function studentRow(StudentCareer $career, string $year): array
    {
        $program = DegreeProgram::query()->find($career->degree_program_id);
        $fees = TuitionFee::query()->where('student_career_id', $career->id)->where('academic_year', $year)->get();

        return [
            'matricola' => $career->matricola_number,
            'fiscal_code' => $career->fiscal_code,
            'last_name' => $career->last_name,
            'first_name' => $career->first_name,
            'birth_date' => $career->birth_date?->toDateString(),
            'program_code' => $program?->code,
            'ministerial_class' => $program?->ministerial_class,
            'cohort_year' => $career->cohort_year,
            'study_year' => (int) explode('/', $year)[0] - $career->cohort_year + 1,
            'status' => $career->enrollment_status->value,
            'credits' => $career->earned_credits_cfu_ects,
            'enrolled' => $fees->contains(static fn (TuitionFee $f): bool => $f->payment_status !== PaymentStatus::Cancelled),
            'fees_paid' => $fees->filter(static fn (TuitionFee $f): bool => $f->payment_status === PaymentStatus::Paid)->sum(static fn (TuitionFee $f): float => (float) $f->amount),
        ];
    }

    /**
     * @param  array<string, mixed>  $params
     */
    private function institutionCode(array $params): string
    {
        $code = (string) ($params['institution_code'] ?? config('university_sis.institution_code', ''));

        if ($code === '') {
            throw UniversitySisException::because('institution_code_missing');
        }

        return $code;
    }
}
