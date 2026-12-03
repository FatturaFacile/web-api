<?php

declare(strict_types=1);

namespace Modules\Quality\Support;

use Modules\Quality\Models\QmsRcaAnalysis;

/**
 * Validation rules and normalisation of the method specific `content` of a root cause analysis (5 Whys, Ishikawa 6M,
 * 8D report). Unknown keys are dropped so the stored document keeps a predictable shape.
 */
final class RcaContent
{
    /** 5W2H keys of discipline D2. */
    public const array FiveWTwoH = ['who', 'what', 'where', 'when', 'why', 'how', 'how_many'];

    /**
     * @return array<string, array<int, mixed>>
     */
    public static function rules(string $method): array
    {
        return match ($method) {
            QmsRcaAnalysis::FiveWhys => [
                'content.whys' => ['required', 'array', 'min:1', 'max:10'],
                'content.whys.*.question' => ['nullable', 'string', 'max:500'],
                'content.whys.*.answer' => ['required', 'string', 'max:1000'],
            ],
            QmsRcaAnalysis::Ishikawa => [
                'content.categories' => ['required', 'array', static function (string $attribute, mixed $value, callable $fail): void {
                    if (is_array($value) && array_diff(array_keys($value), QmsRcaAnalysis::IshikawaCategories) !== []) {
                        $fail(__('quality_ncr.errors.ishikawa_category'));
                    }
                }],
                'content.categories.*' => ['array', 'max:30'],
                'content.categories.*.*.text' => ['required', 'string', 'max:500'],
                'content.categories.*.*.sub_causes' => ['nullable', 'array', 'max:20'],
                'content.categories.*.*.sub_causes.*' => ['string', 'max:500'],
            ],
            QmsRcaAnalysis::EightD => [
                'content' => ['required', 'array'],
                'content.d1.leader' => ['nullable', 'string', 'max:190'],
                'content.d1.sponsor' => ['nullable', 'string', 'max:190'],
                'content.d1.members' => ['nullable', 'array', 'max:30'],
                'content.d1.members.*.name' => ['required', 'string', 'max:190'],
                'content.d1.members.*.role' => ['nullable', 'string', 'max:190'],
                'content.d2' => ['nullable', 'array'],
                'content.d2.*' => ['nullable', 'string', 'max:1000'],
                'content.d3.actions' => ['nullable', 'array', 'max:30'],
                'content.d3.actions.*.description' => ['required', 'string', 'max:1000'],
                'content.d3.actions.*.owner' => ['nullable', 'string', 'max:190'],
                'content.d3.actions.*.verified' => ['nullable', 'boolean'],
                'content.d4.root_cause' => ['nullable', 'string', 'max:2000'],
                'content.d4.escape_point' => ['nullable', 'string', 'max:2000'],
                'content.d4.analysis_ids' => ['nullable', 'array', 'max:10'],
                'content.d4.analysis_ids.*' => ['uuid'],
                'content.d5.selected_actions' => ['nullable', 'array', 'max:30'],
                'content.d5.selected_actions.*' => ['string', 'max:1000'],
                'content.d6.implementation' => ['nullable', 'string', 'max:2000'],
                'content.d6.validation' => ['nullable', 'string', 'max:2000'],
                'content.d7.measures' => ['nullable', 'array', 'max:30'],
                'content.d7.measures.*.type' => ['required', 'in:fmea,control_plan,sop,training,other'],
                'content.d7.measures.*.description' => ['required', 'string', 'max:1000'],
                'content.d8.recognition' => ['nullable', 'string', 'max:2000'],
                'content.d8.signed_off_by' => ['nullable', 'string', 'max:190'],
                'content.d8.closed' => ['nullable', 'boolean'],
            ],
            default => [],
        };
    }

    /**
     * Keeps only the documented keys of the content of a method.
     *
     * @param  array<string, mixed>  $content
     * @return array<string, mixed>
     */
    public static function normalise(string $method, array $content): array
    {
        return match ($method) {
            QmsRcaAnalysis::FiveWhys => ['whys' => array_values(array_map(
                static fn (array $why): array => ['question' => $why['question'] ?? null, 'answer' => (string) ($why['answer'] ?? '')],
                (array) ($content['whys'] ?? []),
            ))],
            QmsRcaAnalysis::Ishikawa => ['categories' => self::ishikawa((array) ($content['categories'] ?? []))],
            QmsRcaAnalysis::EightD => self::eightD($content),
            default => [],
        };
    }

    /**
     * @param  array<string, mixed>  $categories
     * @return array<string, list<array{text: string, sub_causes: list<string>}>>
     */
    private static function ishikawa(array $categories): array
    {
        $result = array_fill_keys(QmsRcaAnalysis::IshikawaCategories, []);
        foreach ($categories as $category => $causes) {
            $result[$category] = array_values(array_map(
                static fn (array $cause): array => ['text' => (string) $cause['text'], 'sub_causes' => array_values(array_map('strval', (array) ($cause['sub_causes'] ?? [])))],
                (array) $causes,
            ));
        }

        return $result;
    }

    /**
     * @param  array<string, mixed>  $content
     * @return array<string, mixed>
     */
    private static function eightD(array $content): array
    {
        $d = static fn (string $key): array => (array) ($content[$key] ?? []);

        return [
            'd1' => ['leader' => $d('d1')['leader'] ?? null, 'sponsor' => $d('d1')['sponsor'] ?? null, 'members' => array_values((array) ($d('d1')['members'] ?? []))],
            'd2' => array_intersect_key($d('d2'), array_flip(self::FiveWTwoH)),
            'd3' => ['actions' => array_values((array) ($d('d3')['actions'] ?? []))],
            'd4' => ['root_cause' => $d('d4')['root_cause'] ?? null, 'escape_point' => $d('d4')['escape_point'] ?? null, 'analysis_ids' => array_values((array) ($d('d4')['analysis_ids'] ?? []))],
            'd5' => ['selected_actions' => array_values((array) ($d('d5')['selected_actions'] ?? []))],
            'd6' => ['implementation' => $d('d6')['implementation'] ?? null, 'validation' => $d('d6')['validation'] ?? null],
            'd7' => ['measures' => array_values((array) ($d('d7')['measures'] ?? []))],
            'd8' => ['recognition' => $d('d8')['recognition'] ?? null, 'signed_off_by' => $d('d8')['signed_off_by'] ?? null, 'closed' => (bool) ($d('d8')['closed'] ?? false)],
        ];
    }
}
