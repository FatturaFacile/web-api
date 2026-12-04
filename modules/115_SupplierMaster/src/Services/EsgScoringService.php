<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Support\Collection;
use Modules\SupplierMaster\Domain\Enums\EsgPillar;
use Modules\SupplierMaster\Domain\Enums\QuestionType;
use Modules\SupplierMaster\Models\EsgQuestion;

/**
 * Scores the answers of a qualification questionnaire on a 0-100 scale: each answer by its question type, each pillar
 * (E, S, G, C) as the weighted average of its questions and the overall score as the average of the pillars that have
 * questions.
 */
final class EsgScoringService
{
    /**
     * @param  mixed  $value  true/false, an option value, a list of option values, a number, or a truthy flag for a file
     * @param  bool  $hasEvidence  an evidence attachment is linked to the answer
     */
    public function scoreAnswer(EsgQuestion $question, mixed $value, bool $hasEvidence = false): ?float
    {
        if ($value === null || $value === '' || $value === []) {
            return $question->question_type === QuestionType::File && $hasEvidence ? 100.0 : null;
        }

        $score = match ($question->question_type) {
            QuestionType::Boolean => filter_var($value, FILTER_VALIDATE_BOOLEAN) ? 100.0 : 0.0,
            QuestionType::SingleChoice => $this->optionScore($question, (string) (is_array($value) ? ($value[0] ?? '') : $value)),
            QuestionType::MultipleChoice => min(100.0, array_sum(array_map(fn (mixed $option): float => $this->optionScore($question, (string) $option), (array) $value))),
            QuestionType::Numeric => $this->numericScore($question, (float) $value),
            QuestionType::File => $hasEvidence || filter_var($value, FILTER_VALIDATE_BOOLEAN) ? 100.0 : 0.0,
        };

        return round($score, 2);
    }

    /**
     * @param  Collection<int, EsgQuestion>  $questions
     * @param  array<string, ?float>  $scores  question id => answer score (missing or null = unanswered)
     * @return array{pillars: array<string, ?float>, overall: ?float}
     */
    public function summarise(Collection $questions, array $scores): array
    {
        $pillars = [];

        foreach (EsgPillar::cases() as $pillar) {
            $inPillar = $questions->filter(static fn (EsgQuestion $question): bool => $question->pillar === $pillar);

            if ($inPillar->isEmpty()) {
                continue;
            }

            $weighted = 0.0;
            $weights = 0.0;

            foreach ($inPillar as $question) {
                $score = $scores[$question->id] ?? null;

                // An unanswered optional question is left out; an unanswered required one counts as zero.
                if ($score === null && ! $question->is_required) {
                    continue;
                }

                $weight = (float) $question->weight;
                $weighted += ($score ?? 0.0) * $weight;
                $weights += $weight;
            }

            $pillars[$pillar->value] = $weights > 0 ? round($weighted / $weights, 2) : null;
        }

        $available = array_values(array_filter($pillars, static fn (?float $value): bool => $value !== null));

        return ['pillars' => $pillars, 'overall' => $available === [] ? null : round(array_sum($available) / count($available), 2)];
    }

    private function optionScore(EsgQuestion $question, string $value): float
    {
        foreach ((array) $question->options as $option) {
            if ((string) $option['value'] === $value) {
                return (float) $option['score'];
            }
        }

        return 0.0;
    }

    private function numericScore(EsgQuestion $question, float $value): float
    {
        $rules = (array) $question->numeric_rules;
        $min = (float) ($rules['min'] ?? 0);
        $max = (float) ($rules['max'] ?? 100);

        if ($max <= $min) {
            return 0.0;
        }

        $ratio = max(0.0, min(1.0, ($value - $min) / ($max - $min)));

        return ($rules['higher_is_better'] ?? true) ? $ratio * 100 : (1 - $ratio) * 100;
    }
}
