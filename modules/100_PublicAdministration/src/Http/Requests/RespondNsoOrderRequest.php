<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PublicAdministration\Domain\Enums\NsoResponseAction;

/**
 * The answer of the supplier to an NSO order: accept, reject, change (with the lines as confirmed) or cancel.
 */
final class RespondNsoOrderRequest extends FormRequest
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
            'action' => ['required', Rule::enum(NsoResponseAction::class)],
            'note' => ['nullable', 'string', 'max:1000', 'required_if:action,reject', 'required_if:action,cancel'],
            'lines' => ['nullable', 'array', 'required_if:action,change'],
            'lines.*.line_id' => ['required', 'string', 'max:20'],
            'lines.*.quantity' => ['required', 'numeric', 'gt:0'],
            'lines.*.unit_price' => ['required', 'numeric', 'min:0'],
        ];
    }
}
