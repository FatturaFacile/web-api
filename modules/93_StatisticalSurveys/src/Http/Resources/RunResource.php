<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\StatisticalSurveys\Application\Services\StatisticalSurveyTexts;
use Modules\StatisticalSurveys\Domain\Enums\PlausibilityStatus;
use Modules\StatisticalSurveys\Models\DeclarationRun;

/**
 * A declaration run: the plausibility report with localized messages and, when requested, the questionnaire grouped by official section.
 *
 * @mixin DeclarationRun
 */
final class RunResource extends JsonResource
{
    public function __construct($resource, private readonly bool $withSections = true)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $texts = app(StatisticalSurveyTexts::class);
        $obligation = $this->obligation;
        $data = [
            'id' => $this->id,
            'obligation_id' => $this->obligation_id,
            'run_number' => $this->run_number,
            'compiled_at' => $this->compiled_at->toIso8601String(),
            'compiled_by_user_id' => $this->compiled_by_user_id,
            'export_format' => $this->export_format->value,
            'plausibility_status' => $this->plausibility_status->value,
            'plausibility_results' => array_map(static function (array $check) use ($texts): array {
                $replace = ['expected' => $check['expected'], 'actual' => $check['actual']];

                return $check + ['message' => $texts->text($check['message_key'], $replace), 'hint' => $texts->text($check['hint_key'], $replace)];
            }, (array) $this->plausibility_results),
            'export_blocked' => $this->plausibility_status === PlausibilityStatus::FAILED,
            'has_file' => $this->generated_file_path !== null,
            'generated_file_checksum' => $this->generated_file_checksum,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'protocol_receipt_number' => $this->protocol_receipt_number,
            'has_receipt_attachment' => $this->receipt_attachment_path !== null,
            'obligation' => new ObligationResource($obligation),
        ];

        if ($this->withSections) {
            $sections = [];

            foreach ($this->fields as $field) {
                $sections[$field->section_code]['section_code'] = $field->section_code;
                $sections[$field->section_code]['label_key'] = 'STATSURVEY.SECTION.'.$field->section_code;
                $sections[$field->section_code]['fields'][] = new FieldResource($field, $obligation->authority, $obligation->survey_code);
            }

            $data['sections'] = array_values($sections);
        }

        return $data;
    }
}
