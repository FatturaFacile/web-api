<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Handlers;

use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Models\ServiceVisit;

/**
 * Changes of a planned visit: new date, technician or crew, or cancellation. A completed or cancelled visit is final.
 */
final class VisitHandler
{
    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException visit_not_found, visit_not_open
     */
    public function update(string $id, array $data): ServiceVisit
    {
        $visit = ServiceVisit::query()->find($id) ?? throw PoolWellnessException::because('visit_not_found', [], 404);

        if ($visit->status !== VisitStatus::PLANNED) {
            throw PoolWellnessException::because('visit_not_open');
        }

        $changes = array_intersect_key($data, array_flip(['scheduled_date', 'technician_id', 'crew_label', 'status']));
        $visit->update(array_filter($changes, static fn (mixed $value): bool => $value !== null));

        return $visit->refresh();
    }
}
