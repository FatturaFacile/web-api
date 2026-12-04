<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierMaster\Models\EsgQuestion;
use Modules\SupplierMaster\Models\Onboarding;
use Modules\SupplierMaster\Models\OnboardingAnswer;

/**
 * An onboarding with the questions of its questionnaire, the answers given and the score breakdown.
 *
 * @property Onboarding $resource
 */
final class OnboardingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $onboarding = $this->resource;
        $onboarding->loadMissing('questionnaire.questions', 'answers');
        $answers = $onboarding->answers->keyBy('question_id');

        return [
            'id' => (string) $onboarding->id,
            'supplier_id' => (string) $onboarding->supplier_id,
            'status' => $onboarding->status->value,
            'questionnaire' => ['id' => (string) $onboarding->questionnaire->id, 'code' => $onboarding->questionnaire->code, 'version' => $onboarding->questionnaire->version, 'title_key' => $onboarding->questionnaire->title_key],
            'checklist' => $onboarding->checklist,
            'pillar_scores' => $onboarding->pillar_scores,
            'overall_score' => $onboarding->overall_score === null ? null : (float) $onboarding->overall_score,
            'submitted_at' => $onboarding->submitted_at?->toIso8601String(),
            'decided_at' => $onboarding->decided_at?->toIso8601String(),
            'decision_notes' => $onboarding->decision_notes,
            'signoff' => $onboarding->signoff,
            'questions' => $onboarding->questionnaire->questions->map(static function (EsgQuestion $question) use ($answers): array {
                /** @var OnboardingAnswer|null $answer */
                $answer = $answers->get($question->id);

                return [
                    'id' => (string) $question->id,
                    'code' => $question->code,
                    'pillar' => $question->pillar->value,
                    'question_type' => $question->question_type->value,
                    'weight' => (float) $question->weight,
                    'is_required' => $question->is_required,
                    'requires_evidence' => $question->requires_evidence,
                    'options' => $question->options,
                    'numeric_rules' => $question->numeric_rules,
                    'label_key' => $question->label_key,
                    'answer' => $answer === null ? null : ['value' => $answer->value, 'evidence_attachment_id' => $answer->evidence_attachment_id, 'score' => $answer->score === null ? null : (float) $answer->score],
                ];
            })->values()->all(),
        ];
    }
}
