<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Support\Facades\Gate;
use Modules\SupplierMaster\Http\Requests\UpdateRatingSettingsRequest;
use Modules\SupplierMaster\Http\Resources\RatingSettingsResource;
use Modules\SupplierMaster\Services\RatingSettingsService;

/**
 * Rating weights, minimum score, purchase order block policy and certification alert days of the company.
 */
final class SettingsController extends Controller
{
    public function __construct(private readonly RatingSettingsService $settings) {}

    public function show(): RatingSettingsResource
    {
        return new RatingSettingsResource($this->settings->current());
    }

    public function update(UpdateRatingSettingsRequest $request): RatingSettingsResource
    {
        Gate::authorize('supplier-master.configure');

        return new RatingSettingsResource($this->settings->update($request->validated()));
    }
}
