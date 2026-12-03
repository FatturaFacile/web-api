<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use App\Contracts\PdfGenerator;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamInspectionSchedule;
use Modules\IndustrialEam\Models\EamRegisterEntry;

/**
 * The inspection ready export of the safety register of a jurisdiction: the SUVA / EKAS register (Switzerland) or the D.Lgs. 81/08 Art. 71 control register of
 * the machines (Italy), as data (JSON) and as a printable PDF. It carries the signed entries, the verification of the hash chain, the statutory inspections
 * coming due and, for Italy, the machines under the Industria 4.0 / Transizione 5.0 tax credit with their sworn appraisal. All headings come from the
 * EAM.REG.* rows of the translation store in the active language.
 */
final class RegisterReportService
{
    public function __construct(
        private readonly SafetyRegisterService $register,
        private readonly StrategyResolver $strategies,
        private readonly EamDictionary $dictionary,
        private readonly PdfGenerator $pdf,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function report(Jurisdiction $jurisdiction, ?string $from, ?string $to, ?string $locale): array
    {
        $strategy = $this->strategies->for($jurisdiction);
        $texts = $this->dictionary->texts($locale);

        $entries = $this->register->entries($jurisdiction, $from, $to)->map(static fn (EamRegisterEntry $entry): array => [
            'id' => (string) $entry->id,
            'signed_at' => $entry->signed_at->toIso8601String(),
            'asset_code' => $entry->asset?->asset_code,
            'asset_name' => $entry->asset?->name,
            'work_order_number' => $entry->workOrder?->work_order_number,
            'inspection_type' => $texts['EAM.REG.TYPE.'.$entry->inspection_type] ?? $entry->inspection_type,
            'regulation_reference' => $entry->regulation_reference,
            'outcome' => $entry->outcome->value,
            'outcome_label' => $texts['EAM.ENUM.OUTCOME.'.$entry->outcome->value] ?? $entry->outcome->value,
            'inspector_name' => $entry->inspector_name,
            'inspector_license_or_body' => $entry->inspector_license_or_body,
            'next_mandatory_inspection_date' => $entry->next_mandatory_inspection_date?->toDateString(),
            'entry_hash' => $entry->entry_hash,
        ])->all();

        $due = $this->register->due($jurisdiction)->map(static fn (EamInspectionSchedule $schedule): array => [
            'asset_code' => $schedule->asset?->asset_code,
            'asset_name' => $schedule->asset?->name,
            'inspection_type' => $texts['EAM.REG.TYPE.'.$schedule->inspection_type] ?? $schedule->inspection_type,
            'inspecting_body' => $schedule->inspecting_body,
            'next_due_on' => $schedule->next_due_on?->toDateString(),
            'status' => (string) $schedule->getAttribute('due_status'),
            'status_label' => $texts['EAM.REG.DUE_STATUS.'.$schedule->getAttribute('due_status')] ?? (string) $schedule->getAttribute('due_status'),
            'findings' => array_map(static fn (string $code): string => $texts['EAM.REG.FINDING.'.$code] ?? $code, (array) $schedule->getAttribute('findings')),
        ])->all();

        $taxCredit = [];

        if ($jurisdiction === Jurisdiction::ItDlgs81) {
            $taxCredit = EamAsset::query()->where('jurisdiction', $jurisdiction->value)->where('tax_credit_program', '!=', 'none')->orderBy('asset_code')->get()
                ->map(fn (EamAsset $asset): array => [
                    'asset_code' => $asset->asset_code,
                    'asset_name' => $asset->name,
                    'program' => $texts['EAM.ENUM.TAX_CREDIT.'.$asset->tax_credit_program->value] ?? $asset->tax_credit_program->value,
                    'appraisal_reference' => $asset->sworn_appraisal_reference,
                    'appraisal_date' => $asset->sworn_appraisal_date?->toDateString(),
                    'findings' => array_map(static fn (string $code): string => $texts['EAM.REG.FINDING.'.$code] ?? $code, $this->strategies->for($jurisdiction)->findings($asset->tax_credit_program, $asset->sworn_appraisal_reference)),
                ])->all();
        }

        return [
            'jurisdiction' => $jurisdiction->value,
            'title' => $texts['EAM.REG.TITLE.'.$jurisdiction->value] ?? $jurisdiction->value,
            'regulation' => $strategy->regulationReference(),
            'authority_bodies' => $strategy->authorityBodies(),
            'generated_at' => now()->format('Y-m-d H:i'),
            'chain_valid' => $this->register->chainIsValid($jurisdiction),
            'period' => ['from' => $from, 'to' => $to],
            'entries' => $entries,
            'due_inspections' => $due,
            'tax_credit_assets' => $taxCredit,
        ];
    }

    /**
     * @return array{content: string, filename: string}
     */
    public function pdf(Jurisdiction $jurisdiction, ?string $from, ?string $to, ?string $locale): array
    {
        $report = $this->report($jurisdiction, $from, $to, $locale);

        $content = $this->pdf->render('eam::register', [
            'text' => $this->dictionary->texts($locale),
            'report' => $report,
        ]);

        return ['content' => $content, 'filename' => 'safety-register-'.strtolower($jurisdiction->value).'-'.now()->format('Ymd').'.pdf'];
    }
}
