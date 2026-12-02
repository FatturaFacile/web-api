<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services;

use App\Models\User;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeDocumentAccessLog;
use Modules\HumanResources\Models\EmployeeDocumentDelivery;
use Modules\HumanResources\Models\PayslipSplitBatch;
use setasign\Fpdi\Fpdi;
use Smalot\PdfParser\Parser;

/**
 * Splits multi-page cumulative payroll PDFs (Zucchetti, TeamSystem, Abacus, Bexio, Swissdec)
 * into individual employee documents using Codice Fiscale, Swiss AHV/AVS, or EmployeeCode.
 */
final class PayslipPdfSplitterService
{
    public function __construct(
        private readonly FiscalIdentifierValidator $validator,
    ) {}

    public function splitAndPublish(
        string $sourcePdfPath,
        string $originalFilename,
        string $tenantId,
        ?string $legalEntityId,
        string $documentType,
        int $periodYear,
        ?int $periodMonth,
        ?User $actor,
    ): PayslipSplitBatch {
        $batch = PayslipSplitBatch::query()->create([
            'id' => (string) Str::uuid(),
            'tenant_id' => $tenantId,
            'legal_entity_id' => $legalEntityId,
            'uploaded_by_user_id' => $actor?->id,
            'original_filename' => $originalFilename,
            'storage_disk' => 'local',
            'document_type' => $documentType,
            'period_year' => $periodYear,
            'period_month' => $periodMonth,
            'status' => 'processing',
        ]);

        $parser = new Parser;
        $pdf = $parser->parseFile($sourcePdfPath);
        $pages = $pdf->getPages();
        $totalPages = count($pages);

        /** @var array<string, array{employee: Employee, matched_type: string, pages: list<int>}> $grouped */
        $grouped = [];
        $unmatched = [];
        $lastMatchedEmployeeId = null;
        $lastMatchedType = 'manual';

        foreach ($pages as $index => $page) {
            $pageNumber = $index + 1;
            $text = $page->getText();
            [$employee, $matchedType] = $this->matchEmployeeFromText($tenantId, $text);

            if ($employee !== null) {
                $lastMatchedEmployeeId = (string) $employee->id;
                $lastMatchedType = $matchedType;
                $grouped[$lastMatchedEmployeeId]['employee'] = $employee;
                $grouped[$lastMatchedEmployeeId]['matched_type'] = $matchedType;
                $grouped[$lastMatchedEmployeeId]['pages'][] = $pageNumber;
            } elseif ($lastMatchedEmployeeId !== null && $this->looksLikeContinuationPage($text)) {
                $grouped[$lastMatchedEmployeeId]['pages'][] = $pageNumber;
            } else {
                $lastMatchedEmployeeId = null;
                $unmatched[] = [
                    'page' => $pageNumber,
                    'snippet' => mb_substr(trim(preg_replace('/\s+/', ' ', $text) ?? ''), 0, 160),
                ];
            }
        }

        $matchedPages = 0;
        foreach ($grouped as $entry) {
            /** @var Employee $employee */
            $employee = $entry['employee'];
            /** @var list<int> $pageNumbers */
            $pageNumbers = $entry['pages'];
            $matchedPages += count($pageNumbers);

            $relativePath = sprintf(
                'hcm/vault/%s/%s/%d-%02d-%s.pdf',
                $tenantId,
                $employee->id,
                $periodYear,
                $periodMonth ?? 0,
                (string) Str::uuid()
            );

            $bytes = $this->extractPagesToPdfBytes($sourcePdfPath, $pageNumbers);
            Storage::disk('local')->put($relativePath, $bytes);

            $delivery = EmployeeDocumentDelivery::query()->create([
                'id' => (string) Str::uuid(),
                'tenant_id' => $tenantId,
                'employee_id' => $employee->id,
                'batch_id' => $batch->id,
                'document_type' => $documentType,
                'period_year' => $periodYear,
                'period_month' => $periodMonth,
                'file_path' => $relativePath,
                'file_hash_sha256' => hash('sha256', $bytes),
                'file_size_bytes' => strlen($bytes),
                'matched_identifier_type' => $entry['matched_type'],
                'published_at' => now(),
            ]);

            EmployeeDocumentAccessLog::query()->create([
                'id' => (string) Str::uuid(),
                'tenant_id' => $tenantId,
                'delivery_id' => $delivery->id,
                'employee_id' => $employee->id,
                'actor_user_id' => $actor?->id,
                'action' => 'published',
                'occurred_at' => now(),
            ]);
        }

        $batch->update([
            'total_pages' => $totalPages,
            'matched_pages' => $matchedPages,
            'unmatched_pages' => count($unmatched),
            'unmatched_pages_report' => $unmatched,
            'status' => count($unmatched) > 0 ? 'partial_review_required' : 'completed',
        ]);

        return $batch->fresh() ?? $batch;
    }

    /**
     * @return array{0: Employee|null, 1: string}
     */
    private function matchEmployeeFromText(string $tenantId, string $text): array
    {
        if (preg_match('/756[\.\s]?\d{4}[\.\s]?\d{4}[\.\s]?\d{2}/', $text, $ahvMatch) === 1) {
            $hash = $this->validator->blindIndex($ahvMatch[0]);
            $emp = Employee::query()->where('tenant_id', $tenantId)->where('swiss_ahv_hash', $hash)->first();
            if ($emp !== null) {
                return [$emp, 'swiss_ahv'];
            }
        }

        if (preg_match('/[A-Z]{6}[0-9LMNPQRSTUV]{2}[ABCDEHLMPRST][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]/i', $text, $cfMatch) === 1) {
            $hash = $this->validator->blindIndex($cfMatch[0]);
            $emp = Employee::query()->where('tenant_id', $tenantId)->where('italian_cf_hash', $hash)->first();
            if ($emp !== null) {
                return [$emp, 'italian_cf'];
            }
        }

        if (preg_match('/EMP[-_]?[A-Z0-9]{3,16}/i', $text, $codeMatch) === 1) {
            $emp = Employee::query()->where('tenant_id', $tenantId)->where('employee_number', strtoupper($codeMatch[0]))->first();
            if ($emp !== null) {
                return [$emp, 'employee_code'];
            }
        }

        return [null, 'manual'];
    }

    private function looksLikeContinuationPage(string $text): bool
    {
        return str_contains(strtolower($text), 'pagina 2') || str_contains(strtolower($text), 'page 2');
    }

    /**
     * @param  list<int>  $pageNumbers
     */
    private function extractPagesToPdfBytes(string $sourcePdfPath, array $pageNumbers): string
    {
        $fpdi = new Fpdi;
        $fpdi->setSourceFile($sourcePdfPath);
        foreach ($pageNumbers as $pageNo) {
            $tplId = $fpdi->importPage($pageNo);
            $size = $fpdi->getTemplateSize($tplId);
            $orientation = ($size['width'] > $size['height']) ? 'L' : 'P';
            $fpdi->AddPage($orientation, [$size['width'], $size['height']]);
            $fpdi->useTemplate($tplId);
        }

        return (string) $fpdi->Output('S');
    }
}
