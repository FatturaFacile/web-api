<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Run the campaign now (manual trigger), optionally as a dry run and as of another day.
 */
final class RunCampaignRequest extends FormRequest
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
            'dry_run' => ['nullable', 'boolean'],
            'date' => ['nullable', 'date_format:Y-m-d'],
        ];
    }
}
