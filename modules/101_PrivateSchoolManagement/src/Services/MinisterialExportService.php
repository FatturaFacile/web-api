<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Services;

use Carbon\CarbonImmutable;
use Modules\PrivateSchoolManagement\Models\MinisterialExport;
use Modules\PrivateSchoolManagement\Models\SchoolTuitionInstallment;
use Modules\PrivateSchoolManagement\Models\StudentEnrollmentContract;
use Modules\PrivateSchoolManagement\Models\TermReportCard;

class MinisterialExportService
{
    public function generateSidiMimExport(
        string $tenantId,
        string $academicYearId,
        string $format = 'csv',
        ?string $generatedBy = null,
    ): MinisterialExport {
        $contracts = StudentEnrollmentContract::query()
            ->where('tenant_id', $tenantId)
            ->where('academic_year_id', $academicYearId)
            ->with(['student', 'schoolClass'])
            ->get();

        $reportCards = TermReportCard::query()
            ->where('tenant_id', $tenantId)
            ->where('academic_year_id', $academicYearId)
            ->where('term_period', 'final')
            ->get()
            ->keyBy('student_id');

        $warnings = [];
        $rows = [];
        foreach ($contracts as $contract) {
            $student = $contract->student;
            $class = $contract->schoolClass;
            if ($student === null) {
                continue;
            }
            if (empty($student->fiscal_code)) {
                $warnings[] = "Missing Codice Fiscale for student {$student->student_code}";
            }
            $reportCard = $reportCards->get($student->id);
            $outcome = $reportCard !== null ? $reportCard->outcome : 'in_progress';
            $rows[] = [
                'student_code' => $student->student_code,
                'fiscal_code' => $student->fiscal_code ?? '',
                'last_name' => $student->last_name,
                'first_name' => $student->first_name,
                'birth_date' => $student->birth_date->format('Y-m-d'),
                'enrollment_status' => $contract->status,
                'class_code' => $class !== null ? $class->code : '',
                'track_code' => $class !== null ? ($class->track_code ?? '') : '',
                'bes_flag' => $student->bes_flag ? '1' : '0',
                'disability_flag' => $student->disability_flag ? '1' : '0',
                'outcome' => $outcome,
            ];
        }

        $payload = $format === 'xml'
            ? $this->toXml('SidiAnagrafeStudenti', 'StudentRecord', $rows)
            : $this->toCsv(
                ['student_code', 'fiscal_code', 'last_name', 'first_name', 'birth_date', 'enrollment_status', 'class_code', 'track_code', 'bes_flag', 'disability_flag', 'outcome'],
                $rows,
            );

        return MinisterialExport::create([
            'tenant_id' => $tenantId,
            'academic_year_id' => $academicYearId,
            'export_type' => 'it_sidi_mim',
            'format' => $format,
            'record_count' => count($rows),
            'total_amount_cents' => 0,
            'validation_warnings_json' => json_encode($warnings, JSON_THROW_ON_ERROR),
            'file_name' => "sidi_mim_anagrafe_{$academicYearId}.{$format}",
            'content_payload' => $payload,
            'generated_by' => $generatedBy,
            'generated_at' => CarbonImmutable::now(),
        ]);
    }

    /**
     * Italy Agenzia delle Entrate 730 Precompilato (Spese Scolastiche & Erogazioni Liberali).
     * Strictly cash-basis (principio di cassa) for actually paid amounts in taxYear.
     */
    public function generateAde730Export(
        string $tenantId,
        int $taxYear,
        ?string $generatedBy = null,
    ): MinisterialExport {
        $startOfYear = CarbonImmutable::create($taxYear, 1, 1)->startOfDay();
        $endOfYear = CarbonImmutable::create($taxYear, 12, 31)->endOfDay();

        $installments = SchoolTuitionInstallment::query()
            ->where('tenant_id', $tenantId)
            ->where('status', 'paid')
            ->where('is_eligible_730', true)
            ->whereBetween('paid_at', [$startOfYear, $endOfYear])
            ->with(['contract.student', 'guardian'])
            ->get();

        $warnings = [];
        $aggregated = [];
        $totalAmountCents = 0;

        foreach ($installments as $inst) {
            $guardian = $inst->guardian;
            $student = $inst->contract?->student;
            if ($student === null) {
                continue;
            }
            if ($guardian !== null && $guardian->tax_730_opt_out) {
                continue;
            }

            $payerCf = $guardian !== null ? ($guardian->fiscal_code ?? '') : '';
            $studentCf = $student->fiscal_code ?? '';
            if ($payerCf === '' || strlen($payerCf) !== 16) {
                $warnings[] = "Invalid/missing payer Codice Fiscale for installment {$inst->id}";

                continue;
            }
            if ($studentCf === '' || strlen($studentCf) !== 16) {
                $warnings[] = "Invalid/missing student Codice Fiscale for student {$student->student_code}";

                continue;
            }

            $expenseType = $inst->is_voluntary_donation ? 'EROGAZIONE_LIBERALE' : 'SPESA_SCOLASTICA';
            $key = "{$payerCf}|{$studentCf}|{$expenseType}";
            $netPaid = max(0, $inst->paid_amount_cents);

            if (! isset($aggregated[$key])) {
                $aggregated[$key] = [
                    'tax_year' => (string) $taxYear,
                    'payer_fiscal_code' => $payerCf,
                    'student_fiscal_code' => $studentCf,
                    'expense_type' => $expenseType,
                    'paid_amount_eur' => '0.00',
                    '_cents' => 0,
                ];
            }
            $aggregated[$key]['_cents'] += $netPaid;
            $totalAmountCents += $netPaid;
        }

        $rows = [];
        foreach ($aggregated as $entry) {
            $cents = $entry['_cents'];
            unset($entry['_cents']);
            $entry['paid_amount_eur'] = number_format($cents / 100, 2, '.', '');
            $rows[] = $entry;
        }

        $payload = $this->toCsv(
            ['tax_year', 'payer_fiscal_code', 'student_fiscal_code', 'expense_type', 'paid_amount_eur'],
            $rows,
        );

        return MinisterialExport::create([
            'tenant_id' => $tenantId,
            'export_type' => 'it_ade_730',
            'format' => 'csv',
            'tax_year' => $taxYear,
            'record_count' => count($rows),
            'total_amount_cents' => $totalAmountCents,
            'validation_warnings_json' => json_encode($warnings, JSON_THROW_ON_ERROR),
            'file_name' => "ade_730_spese_scolastiche_{$taxYear}.csv",
            'content_payload' => $payload,
            'generated_by' => $generatedBy,
            'generated_at' => CarbonImmutable::now(),
        ]);
    }

    public function generateUstBfsExport(
        string $tenantId,
        string $academicYearId,
        ?string $generatedBy = null,
    ): MinisterialExport {
        $contracts = StudentEnrollmentContract::query()
            ->where('tenant_id', $tenantId)
            ->where('academic_year_id', $academicYearId)
            ->with(['student', 'schoolClass'])
            ->get();

        $rows = [];
        foreach ($contracts as $contract) {
            $student = $contract->student;
            if ($student === null) {
                continue;
            }
            $rows[] = [
                'student_code' => $student->student_code,
                'birth_year' => $student->birth_date->format('Y'),
                'nationality' => $student->nationality,
                'school_level' => $contract->school_level,
                'class_code' => $contract->schoolClass !== null ? $contract->schoolClass->code : '',
                'status' => $contract->status,
            ];
        }

        $payload = $this->toCsv(
            ['student_code', 'birth_year', 'nationality', 'school_level', 'class_code', 'status'],
            $rows,
        );

        return MinisterialExport::create([
            'tenant_id' => $tenantId,
            'academic_year_id' => $academicYearId,
            'export_type' => 'ch_ust_bfs',
            'format' => 'csv',
            'record_count' => count($rows),
            'total_amount_cents' => 0,
            'validation_warnings_json' => '[]',
            'file_name' => "ust_bfs_statistica_{$academicYearId}.csv",
            'content_payload' => $payload,
            'generated_by' => $generatedBy,
            'generated_at' => CarbonImmutable::now(),
        ]);
    }

    /**
     * @param  array<int, string>  $headers
     * @param  array<int, array<string, string>>  $rows
     */
    private function toCsv(array $headers, array $rows): string
    {
        $lines = [implode(';', $headers)];
        foreach ($rows as $row) {
            $lines[] = implode(';', array_map(fn (string $h): string => $row[$h] ?? '', $headers));
        }

        return implode("\n", $lines);
    }

    /**
     * @param  array<int, array<string, string>>  $rows
     */
    private function toXml(string $rootName, string $itemName, array $rows): string
    {
        $xml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<{$rootName}>\n";
        foreach ($rows as $row) {
            $xml .= "  <{$itemName}>\n";
            foreach ($row as $k => $v) {
                $escaped = htmlspecialchars($v, ENT_XML1 | ENT_QUOTES, 'UTF-8');
                $xml .= "    <{$k}>{$escaped}</{$k}>\n";
            }
            $xml .= "  </{$itemName}>\n";
        }
        $xml .= "</{$rootName}>";

        return $xml;
    }
}
