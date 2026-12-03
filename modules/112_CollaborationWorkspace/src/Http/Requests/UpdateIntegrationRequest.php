<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * An administrator picks the channel that receives the alerts of the company.
 */
final class UpdateIntegrationRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'default_alerts_channel_id' => ['nullable', 'string', 'max:120'],
        ];
    }
}
