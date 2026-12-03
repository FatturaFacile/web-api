<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Treasury\Models\SddPreNotification;

/**
 * The advance notice of one direct debit.
 */
final class StoreSddPreNotificationRequest extends FormRequest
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
            'receivable_item_id' => ['required', 'uuid'],
            'collection_date' => ['required', 'date', 'after:today'],
            'channel' => ['nullable', 'string', Rule::in([SddPreNotification::CHANNEL_EMAIL, SddPreNotification::CHANNEL_DOCUMENT])],
        ];
    }
}
