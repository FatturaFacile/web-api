<?php

declare(strict_types=1);

namespace Modules\Esterometro\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class RecordSdiNotificationRequest extends FormRequest
{
    /** Receipt codes the manual endpoint accepts: the same the poll and the webhook deliver. */
    public const array NotificationTypes = ['RC', 'NS', 'MC', 'AT', 'DT', 'NE', 'NEC1', 'NEC2', 'EC', 'MT', 'SE'];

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
            'notification_type' => ['required', 'string', 'in:'.implode(',', self::NotificationTypes)],
            'sdi_identificativo' => ['nullable', 'string', 'max:64'],
            'error_code' => ['nullable', 'string', 'max:30'],
            'error_description' => ['nullable', 'string', 'max:2000'],
            'raw_payload' => ['nullable', 'string'],
        ];
    }
}
