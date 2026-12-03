<?php

declare(strict_types=1);

namespace Modules\Intrastat\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Intrastat\Transmission\TransmissionChannelManager;

/**
 * The record di testa data of the file (same rules as the export) and the channel that delivers it.
 */
final class TransmitDeclarationRequest extends FormRequest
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
            'file_channel' => ['required', 'in:entratel,customs'],
            'user_code' => ['required_if:file_channel,customs', 'nullable', 'string', 'regex:/^[A-Za-z0-9]{4}$/'],
            'customs_section_code' => ['required', 'string', 'regex:/^\d{1,6}$/'],
            'sender_code' => ['nullable', 'string', 'max:16', 'regex:/^[A-Za-z0-9]+$/'],
            'site_progressive' => ['required_if:file_channel,customs', 'nullable', 'integer', 'between:1,999'],
            'transmission_date' => ['nullable', 'date'],
            'sequence' => ['nullable', 'string', 'regex:/^[A-Za-z0-9]{2}$/'],
            'transmission_channel' => ['nullable', Rule::in(TransmissionChannelManager::Channels)],
        ];
    }
}
