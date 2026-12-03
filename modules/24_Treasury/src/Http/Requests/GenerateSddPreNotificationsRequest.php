<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Models\SddPreNotification;

/**
 * Sends the advance notices that are missing for a collection date.
 */
final class GenerateSddPreNotificationsRequest extends FormRequest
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
            'collection_date' => ['required', 'date', 'after:today'],
            'scheme' => ['required', 'string', Rule::in(SddMandate::SCHEMES)],
            'channel' => ['nullable', 'string', Rule::in([SddPreNotification::CHANNEL_EMAIL, SddPreNotification::CHANNEL_DOCUMENT])],
        ];
    }
}
