<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Modules\DockScheduling\Models\LoadingDock;

final class SlotEstimateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('viewAny', LoadingDock::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'loading_dock_id' => ['nullable', 'uuid'],
            'pallet_count' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'parcel_count' => ['nullable', 'integer', 'min:0', 'max:1000000'],
        ];
    }
}
