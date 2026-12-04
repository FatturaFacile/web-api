<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ConversationalPortalAiBot\Application\Services\KnowledgeService;

/**
 * Knowledge base document: manual, warranty terms, FAQ or other, in one language, as plain content or as sections with page references.
 */
final class SaveDocumentRequest extends FormRequest
{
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
            'source_type' => ['required', Rule::in(KnowledgeService::sourceTypes())],
            'source_id' => ['nullable', 'string', 'max:64'],
            'locale' => ['required', Rule::in(['it', 'de', 'fr', 'en'])],
            'title' => ['required', 'string', 'max:190'],
            'content' => ['required_without:sections', 'nullable', 'string', 'max:200000'],
            'sections' => ['required_without:content', 'nullable', 'array', 'max:500'],
            'sections.*.section_ref' => ['nullable', 'string', 'max:190'],
            'sections.*.page_ref' => ['nullable', 'string', 'max:40'],
            'sections.*.content' => ['required', 'string', 'max:50000'],
        ];
    }
}
