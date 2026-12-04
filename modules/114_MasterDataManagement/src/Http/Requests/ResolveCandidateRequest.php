<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;

/**
 * Decision on a deduplication queue candidate (POST).
 */
final class ResolveCandidateRequest extends FormRequest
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
            'action' => ['required', Rule::in([ResolutionAction::Merge->value, ResolutionAction::KeepBoth->value, ResolutionAction::Discard->value])],
            'survivor_partner_id' => ['nullable', 'uuid', 'required_if:action,'.ResolutionAction::Merge->value],
            'field_resolutions' => ['sometimes', 'array'],
            'field_resolutions.*' => ['uuid'],
        ];
    }
}
