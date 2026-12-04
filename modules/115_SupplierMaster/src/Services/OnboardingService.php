<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Event;
use Modules\Procurement\Enums\SupplierQualificationStatus;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierQualificationService;
use Modules\SupplierMaster\Domain\Enums\OnboardingStatus;
use Modules\SupplierMaster\Events\SupplierCertificationChanged;
use Modules\SupplierMaster\Models\EsgQuestionnaire;
use Modules\SupplierMaster\Models\Onboarding;
use Modules\SupplierMaster\Models\OnboardingAnswer;

/**
 * Supplier onboarding workflow: document collection, ESG / compliance questionnaire and the review of the compliance
 * officer, who approves or rejects with a signed-off, audited decision.
 */
final readonly class OnboardingService
{
    public const string DefaultQuestionnaire = 'supplier_qualification';

    public function __construct(
        private EsgScoringService $scoring,
        private CertificationService $certifications,
        private SupplierQualificationService $qualification,
        private SupplierMasterAudit $audit,
    ) {}

    public function activeQuestionnaire(): EsgQuestionnaire
    {
        $questionnaire = EsgQuestionnaire::query()
            ->where('code', self::DefaultQuestionnaire)
            ->where('is_active', true)
            ->orderByRaw('tenant_id IS NULL')
            ->orderByDesc('version')
            ->first();

        if ($questionnaire === null) {
            throw new ProcurementRuleViolation('No active qualification questionnaire is configured.', 'questionnaire');
        }

        return $questionnaire;
    }

    public function current(Supplier $supplier): ?Onboarding
    {
        return Onboarding::query()->where('supplier_id', $supplier->id)->latest('created_at')->first();
    }

    public function start(Supplier $supplier, ?string $userId): Onboarding
    {
        $existing = $this->current($supplier);

        if ($existing !== null && in_array($existing->status, [OnboardingStatus::Draft, OnboardingStatus::InProgress, OnboardingStatus::Submitted], true)) {
            return $existing;
        }

        return DB::transaction(function () use ($supplier, $userId): Onboarding {
            $onboarding = Onboarding::query()->create([
                'supplier_id' => $supplier->id,
                'questionnaire_id' => $this->activeQuestionnaire()->id,
                'status' => OnboardingStatus::Draft->value,
                'created_by' => $userId,
            ]);

            $this->refresh($onboarding);
            $this->qualification->setStatus($supplier, SupplierQualificationStatus::InQualification, null, null);
            $this->audit->record('SUPPLIER_ONBOARDING_STARTED', $onboarding, null, ['questionnaire_id' => $onboarding->questionnaire_id]);

            return $onboarding->refresh();
        });
    }

    /**
     * @param  list<array{question_id: string, value?: mixed, evidence_attachment_id?: ?string}>  $answers
     *
     * @throws ProcurementRuleViolation when the onboarding is no longer editable
     */
    public function saveAnswers(Onboarding $onboarding, array $answers): Onboarding
    {
        if (! $onboarding->status->isEditable()) {
            throw new ProcurementRuleViolation('The questionnaire cannot be changed after it was submitted.', 'status');
        }

        $questions = $onboarding->questionnaire->questions->keyBy('id');

        return DB::transaction(function () use ($onboarding, $answers, $questions): Onboarding {
            foreach ($answers as $answer) {
                $question = $questions->get($answer['question_id']);

                if ($question === null) {
                    throw new ProcurementRuleViolation('The question does not belong to the questionnaire.', 'answers');
                }

                $evidence = $answer['evidence_attachment_id'] ?? null;
                $value = $answer['value'] ?? null;

                OnboardingAnswer::query()->updateOrCreate(
                    ['onboarding_id' => $onboarding->id, 'question_id' => $question->id],
                    ['value' => $value === null ? null : (is_array($value) ? $value : [$value]), 'evidence_attachment_id' => $evidence, 'score' => $this->scoring->scoreAnswer($question, $value, $evidence !== null)],
                );
            }

            $onboarding->update(['status' => OnboardingStatus::InProgress->value]);

            return $this->refresh($onboarding);
        });
    }

    /**
     * Recomputes the pillar scores, the overall score and the checklist from the stored answers.
     */
    public function refresh(Onboarding $onboarding): Onboarding
    {
        $onboarding->loadMissing('questionnaire.questions');
        $answers = $onboarding->answers()->get();
        $scores = $answers->mapWithKeys(static fn (OnboardingAnswer $answer): array => [$answer->question_id => $answer->score === null ? null : (float) $answer->score])->all();
        $summary = $this->scoring->summarise($onboarding->questionnaire->questions, $scores);
        $supplier = $onboarding->supplier;

        $required = $onboarding->questionnaire->questions->where('is_required', true);
        $answered = $required->filter(static fn ($question): bool => ($scores[$question->id] ?? null) !== null)->count();

        $onboarding->update([
            'pillar_scores' => $summary['pillars'],
            'overall_score' => $summary['overall'],
            'checklist' => [
                'documents_collected' => $this->certifications->blockingIssues($supplier) === [],
                'questionnaire_completed' => $required->count() === $answered,
                'required_answered' => $answered,
                'required_total' => $required->count(),
                'compliance_review' => in_array($onboarding->status, [OnboardingStatus::Approved, OnboardingStatus::Rejected], true),
            ],
        ]);

        return $onboarding->refresh();
    }

    /**
     * @throws ProcurementRuleViolation when required answers or evidence are missing
     */
    public function submit(Onboarding $onboarding, ?string $userId): Onboarding
    {
        if (! $onboarding->status->isEditable()) {
            throw new ProcurementRuleViolation('The onboarding was already submitted.', 'status');
        }

        $onboarding = $this->refresh($onboarding);
        $checklist = (array) $onboarding->checklist;

        if (($checklist['questionnaire_completed'] ?? false) !== true) {
            throw new ProcurementRuleViolation('Every required question must be answered before the submission.', 'answers');
        }

        $answers = $onboarding->answers()->get()->keyBy('question_id');

        foreach ($onboarding->questionnaire->questions->where('requires_evidence', true) as $question) {
            if ($answers->get($question->id)?->evidence_attachment_id === null) {
                throw new ProcurementRuleViolation('The evidence of a question is missing.', 'answers');
            }
        }

        $onboarding->update(['status' => OnboardingStatus::Submitted->value, 'submitted_at' => now(), 'submitted_by' => $userId]);
        $this->audit->record('SUPPLIER_ONBOARDING_SUBMITTED', $onboarding, null, ['overall_score' => $onboarding->overall_score]);

        return $onboarding->refresh();
    }

    /**
     * The compliance officer decision. Approval qualifies the supplier, rejection sends it back to prospect status.
     *
     * @param  array{ip?: ?string, user_agent?: ?string}  $meta  digital sign-off metadata
     *
     * @throws ProcurementRuleViolation when the onboarding is not waiting for a decision
     */
    public function decide(Onboarding $onboarding, bool $approve, ?string $notes, string $userId, array $meta = []): Onboarding
    {
        if ($onboarding->status !== OnboardingStatus::Submitted) {
            throw new ProcurementRuleViolation('Only a submitted onboarding can be approved or rejected.', 'status');
        }

        if (! $approve && ($notes === null || trim($notes) === '')) {
            throw new ProcurementRuleViolation('A rejection needs a reason.', 'notes');
        }

        return DB::transaction(function () use ($onboarding, $approve, $notes, $userId, $meta): Onboarding {
            $status = $approve ? OnboardingStatus::Approved : OnboardingStatus::Rejected;
            $decidedAt = now();

            $onboarding->update([
                'status' => $status->value,
                'decided_at' => $decidedAt,
                'decided_by' => $userId,
                'decision_notes' => $notes,
                'signoff' => [
                    'decision' => $status->value,
                    'decided_by' => $userId,
                    'decided_at' => $decidedAt->toIso8601String(),
                    'ip' => $meta['ip'] ?? null,
                    'user_agent' => $meta['user_agent'] ?? null,
                    'overall_score' => $onboarding->overall_score,
                    'digest' => hash('sha256', json_encode([$onboarding->id, $status->value, $onboarding->overall_score, $onboarding->pillar_scores, $userId, $decidedAt->toIso8601String()], JSON_THROW_ON_ERROR)),
                ],
            ]);

            $supplier = $onboarding->supplier;
            $this->qualification->setStatus(
                $supplier,
                $approve ? SupplierQualificationStatus::Qualified : SupplierQualificationStatus::Prospect,
                null,
                $notes,
            );

            $this->refresh($onboarding);
            $this->audit->record($approve ? 'SUPPLIER_ONBOARDING_APPROVED' : 'SUPPLIER_ONBOARDING_REJECTED', $onboarding, null, ['notes' => $notes, 'overall_score' => $onboarding->overall_score]);
            Event::dispatch(new SupplierCertificationChanged((string) $supplier->id, (string) $supplier->tenant_id, 'onboarding_decided'));

            return $onboarding->refresh();
        });
    }

    /**
     * Overall ESG score of the latest approved onboarding, null when the supplier has none.
     */
    public function latestApprovedScore(Supplier $supplier): ?float
    {
        $score = Onboarding::query()
            ->where('supplier_id', $supplier->id)
            ->where('status', OnboardingStatus::Approved->value)
            ->latest('decided_at')
            ->value('overall_score');

        return $score === null ? null : (float) $score;
    }
}
