<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;

/**
 * Microscope photo and extra cost sent to the customer for a 1-click approval.
 */
final class SendQuoteRequest extends FormRequest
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
            'photo' => ['required', 'file', 'image', 'mimes:jpg,jpeg,png,webp', 'max:8192'],
            'finding' => ['nullable', 'string', 'max:255'],
            'quote_delta' => ['required', 'numeric', 'gt:0', 'max:1000000'],
            'channel' => ['nullable', Rule::in(NotifyChannel::values())],
        ];
    }
}
