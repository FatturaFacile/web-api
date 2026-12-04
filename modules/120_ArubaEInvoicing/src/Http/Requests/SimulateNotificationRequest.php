<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaNotificationType;

final class SimulateNotificationRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'transmission_id' => ['required', 'uuid'],
            'notification_type' => ['required', Rule::in(ArubaNotificationType::simulable())],
        ];
    }
}
