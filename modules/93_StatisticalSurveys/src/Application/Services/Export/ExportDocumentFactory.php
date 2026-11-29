<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Export;

use App\Models\Tenant;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Domain\ValueObjects\ReferencePeriod;
use Modules\StatisticalSurveys\Models\DeclarationRun;

/**
 * Builds the export content of a run from its declared values: every figure is written in the official unit (1000 CHF / 1000 EUR for the thousands
 * rules) and the wage structure survey adds the anonymised employee records.
 */
final class ExportDocumentFactory
{
    public function __construct(private readonly SurveyCatalog $catalog, private readonly LseEmployeeRecordBuilder $records) {}

    public function forRun(DeclarationRun $run): ExportDocument
    {
        $run->loadMissing('obligation');
        $obligation = $run->obligation;
        $survey = $obligation->survey_code;
        $tenant = Tenant::query()->findOrFail($obligation->tenant_id);
        $fields = [];

        foreach ($run->fields()->get() as $field) {
            $definition = $this->catalog->field($survey, $field->field_code);
            $scale = $definition?->rounding->scale() ?? 1;

            $fields[] = [
                'section' => $field->section_code,
                'field' => $field->field_code,
                'unit' => $field->unit === 'MONEY' ? $obligation->authority->currency() : $field->unit,
                'scale' => $scale,
                'value' => $field->effectiveValue() / $scale,
                'raw' => (float) $field->computed_raw_value,
                'overridden' => $field->is_overridden,
            ];
        }

        return new ExportDocument(
            $survey,
            $obligation->authority,
            $run->export_format,
            $obligation->reference_period,
            $run->run_number,
            now()->toIso8601String(),
            [
                'name' => (string) ($tenant->name ?? ''),
                'legal_name' => (string) ($tenant->legal_name ?? ''),
                'vat_number' => (string) ($tenant->vat_number ?? ''),
                'uid_number' => (string) ($tenant->uid_number ?? ''),
                'fiscal_code' => (string) ($tenant->fiscal_code ?? ''),
                'country' => (string) ($tenant->country ?? ''),
            ],
            $fields,
            $survey === SurveyCode::LSE_RSS ? $this->records->build((string) $obligation->tenant_id, ReferencePeriod::forSurvey($survey, $obligation->reference_period)) : [],
        );
    }
}
