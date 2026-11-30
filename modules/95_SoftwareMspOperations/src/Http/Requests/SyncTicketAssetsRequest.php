<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Replacement of the configuration items linked to a ticket.
 */
final class SyncTicketAssetsRequest extends FormRequest
{
    use MspRules;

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
            'asset_ids' => ['present', 'array', 'max:50'],
            'asset_ids.*' => ['uuid', $this->inTenant('customer_it_assets')],
        ];
    }
}
