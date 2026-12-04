<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Inventory\Models\InventoryPeriodClosing;

/**
 * Reopening a closed inventory period needs a reason, which is kept with the audit trail.
 */
final class ReopenPeriodRequest extends FormRequest
{
    public function authorize(): bool
    {
        $closing = InventoryPeriodClosing::query()->find((string) $this->route('id'));

        // An unknown id is a 404 of the controller, not a 403.
        return $closing === null || ($this->user()?->can('reopen', $closing) ?? false);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'reason' => ['required', 'string', 'min:5', 'max:1000'],
        ];
    }
}
