<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Handlers;

use Illuminate\Http\UploadedFile;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\StatisticalSurveys\Application\Services\Export\ExportDocumentFactory;
use Modules\StatisticalSurveys\Application\Services\Export\OfficialFileWriter;
use Modules\StatisticalSurveys\Application\Services\RunRecalculator;
use Modules\StatisticalSurveys\Domain\Enums\ObligationStatus;
use Modules\StatisticalSurveys\Domain\Enums\PlausibilityStatus;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Domain\Services\RoundingPolicy;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Models\DeclarationRun;
use Modules\StatisticalSurveys\Models\FieldValue;

/**
 * Working on a declaration run: audited manual overrides of a figure (mandatory reason, the totals and the plausibility checks are recalculated at once),
 * the generation of the official file (blocked while an ERROR level check fails) and the registration of the submission receipt.
 */
final class RunHandler
{
    public function __construct(
        private readonly SurveyCatalog $catalog,
        private readonly RoundingPolicy $rounding,
        private readonly RunRecalculator $recalculator,
        private readonly ExportDocumentFactory $documents,
        private readonly OfficialFileWriter $writer,
    ) {}

    public function findRun(string $runId): DeclarationRun
    {
        return DeclarationRun::query()->with('obligation')->find($runId) ?? throw StatisticalSurveysException::because('run_not_found', [], 404);
    }

    public function findField(DeclarationRun $run, string $fieldId): FieldValue
    {
        return FieldValue::query()->where('declaration_run_id', $run->getKey())->find($fieldId) ?? throw StatisticalSurveysException::because('field_not_found', [], 404);
    }

    public function overrideField(string $runId, string $fieldId, ?float $value, ?string $reason, ?string $userId): DeclarationRun
    {
        $run = $this->findRun($runId);
        $this->assertOpen($run);
        $field = $this->findField($run, $fieldId);

        if ($value !== null && trim((string) $reason) === '') {
            throw StatisticalSurveysException::because('override_reason_required');
        }

        return DB::transaction(function () use ($run, $field, $value, $reason, $userId): DeclarationRun {
            if ($value === null) {
                $field->fill(['manual_override_value' => null, 'override_reason' => null, 'is_overridden' => false, 'overridden_by' => null, 'overridden_at' => null]);
            } else {
                $definition = $this->catalog->field($run->obligation->survey_code, $field->field_code);
                $rounded = $definition === null ? round($value, 4) : $this->rounding->round($value, $definition->rounding);
                $field->fill(['manual_override_value' => $rounded, 'override_reason' => trim((string) $reason), 'is_overridden' => true, 'overridden_by' => $userId, 'overridden_at' => Carbon::now()]);
            }

            $field->save();

            return $this->recalculator->recalculate($run);
        });
    }

    /**
     * Generates (or returns) the official file of the run and moves the obligation to VALIDATED.
     *
     * @return array{disk: string, path: string, name: string, mime: string}
     */
    public function export(string $runId): array
    {
        $run = $this->findRun($runId);

        if ($run->plausibility_status === PlausibilityStatus::FAILED) {
            throw StatisticalSurveysException::because('export_blocked');
        }

        $disk = (string) config('statistical_surveys.disk');
        $format = $run->export_format;

        if ($run->generated_file_path === null || ! Storage::disk($disk)->exists($run->generated_file_path)) {
            $content = $this->writer->render($this->documents->forRun($run));
            $path = sprintf('statistical-surveys/%s/%s-%s-run%d.%s', $run->tenant_id, strtolower($run->obligation->survey_code->value), $run->obligation->reference_period, $run->run_number, $format->extension());
            Storage::disk($disk)->put($path, $content);
            $run->generated_file_path = $path;
            $run->generated_file_checksum = hash('sha256', $content);
            $run->save();
        }

        $obligation = $run->obligation;

        if (! $obligation->status->isFrozen()) {
            $obligation->status = ObligationStatus::VALIDATED;
            $obligation->save();
        }

        return [
            'disk' => $disk,
            'path' => (string) $run->generated_file_path,
            'name' => sprintf('%s_%s_run%d.%s', strtolower($obligation->survey_code->value), $obligation->reference_period, $run->run_number, $format->extension()),
            'mime' => $format->mimeType(),
        ];
    }

    /**
     * @param  array{protocol_receipt_number: string, submitted_at?: string|null, acknowledged?: bool}  $data
     */
    public function submitReceipt(string $runId, array $data, ?UploadedFile $file): DeclarationRun
    {
        $run = $this->findRun($runId);
        $obligation = $run->obligation;
        $latest = (int) DeclarationRun::query()->where('obligation_id', $obligation->getKey())->max('run_number');

        if ($obligation->status->isFrozen() && $run->submitted_at !== null && $run->protocol_receipt_number === $data['protocol_receipt_number'] && $file === null) {
            return $run;
        }

        if ($run->run_number !== $latest) {
            throw StatisticalSurveysException::because('run_not_latest', [], 409);
        }

        if ($run->plausibility_status === PlausibilityStatus::FAILED) {
            throw StatisticalSurveysException::because('export_blocked');
        }

        if ($run->generated_file_path === null) {
            throw StatisticalSurveysException::because('export_required');
        }

        return DB::transaction(function () use ($run, $obligation, $data, $file): DeclarationRun {
            $run->submitted_at = ($data['submitted_at'] ?? null) !== null ? Carbon::parse($data['submitted_at']) : Carbon::now();
            $run->protocol_receipt_number = $data['protocol_receipt_number'];

            if ($file !== null) {
                $run->receipt_attachment_path = $file->storeAs(
                    sprintf('statistical-surveys/%s/receipts', $run->tenant_id),
                    sprintf('%s-run%d.%s', $obligation->getKey(), $run->run_number, $file->getClientOriginalExtension() ?: 'bin'),
                    (string) config('statistical_surveys.disk'),
                ) ?: null;
            }

            $run->save();
            $obligation->status = ($data['acknowledged'] ?? true) ? ObligationStatus::ACKNOWLEDGED : ObligationStatus::SUBMITTED;
            $obligation->save();

            return $run->refresh();
        });
    }

    private function assertOpen(DeclarationRun $run): void
    {
        if ($run->obligation->status->isFrozen()) {
            throw StatisticalSurveysException::because('obligation_frozen', [], 409);
        }
    }
}
