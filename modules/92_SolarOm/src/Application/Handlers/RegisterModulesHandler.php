<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\PlantElement;

/**
 * Registers the modules of a string with their serial numbers and factory flash-test data in one transaction.
 */
final class RegisterModulesHandler
{
    /**
     * @param  list<array<string, mixed>>  $modules
     *
     * @throws SolarOmException string_not_found
     */
    public function handle(string $stringId, array $modules, ?string $userId): int
    {
        $string = PlantElement::query()->where('element_kind', 'string')->find($stringId) ?? throw SolarOmException::because('string_not_found', [], 404);

        DB::transaction(function () use ($string, $modules, $userId): void {
            foreach ($modules as $row) {
                (new ModuleSerial($row + ['plant_id' => $string->plant_id, 'string_id' => $string->id, 'created_by' => $userId]))->save();
            }
        });

        return count($modules);
    }
}
