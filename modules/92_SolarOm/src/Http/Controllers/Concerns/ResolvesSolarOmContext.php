<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers\Concerns;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\SolarOm\Models\PlantTwin;

trait ResolvesSolarOmContext
{
    private function authorizeRead(): void
    {
        Gate::authorize('viewAny', PlantTwin::class);
    }

    private function authorizeWrite(): void
    {
        Gate::authorize('manage', PlantTwin::class);
    }

    private function userId(Request $request): ?string
    {
        $id = $request->user()?->getAuthIdentifier();

        return $id === null ? null : (string) $id;
    }

    private function plant(string $id): PlantTwin
    {
        return PlantTwin::query()->findOrFail($id);
    }

    private function message(string $key): string
    {
        return __('solar_om.messages.'.$key);
    }

    private function date(Request $request, string $key, CarbonImmutable $default): CarbonImmutable
    {
        $value = $request->query($key);

        return is_string($value) && $value !== '' ? CarbonImmutable::parse($value) : $default;
    }
}
