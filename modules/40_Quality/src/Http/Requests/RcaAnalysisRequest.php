<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Quality\Models\QmsRcaAnalysis;
use Modules\Quality\Support\RcaContent;

/**
 * Opening (POST, the method is chosen) or editing (PUT, the method is fixed by the stored analysis) a root cause analysis.
 */
final class RcaAnalysisRequest extends QualityFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $base = [
            'problem_statement' => ['required', 'string', 'max:1000'],
            'root_cause' => ['nullable', 'string', 'max:4000'],
            'verification_notes' => ['nullable', 'string', 'max:4000'],
        ];

        if ($this->isMethod('PUT')) {
            $analysis = QmsRcaAnalysis::query()->find((string) $this->route('analysisId'));
            $method = $analysis->method ?? '';

            return array_map(static fn (array $rule): array => ['sometimes', ...$rule], $base)
                + array_map(static fn (array $rule): array => $rule[0] === 'required' ? ['sometimes', ...array_slice($rule, 1)] : $rule, RcaContent::rules($method));
        }

        $method = (string) $this->input('method');

        return ['method' => ['required', Rule::in(QmsRcaAnalysis::Methods)]] + $base + RcaContent::rules($method);
    }
}
