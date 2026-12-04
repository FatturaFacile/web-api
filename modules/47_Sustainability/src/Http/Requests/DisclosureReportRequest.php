<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Sustainability\Models\EsgDisclosureReport;
use Modules\Sustainability\Models\EsgReportingPeriod;

/**
 * The disclosure package to generate: standard, file format and the language of the document.
 */
final class DisclosureReportRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware and the policy.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'standard' => ['required', Rule::in(EsgReportingPeriod::Standards)],
            'format' => ['required', Rule::in(EsgDisclosureReport::Formats)],
            'locale' => ['nullable', Rule::in(['it', 'en', 'de', 'fr'])],
        ];
    }
}
