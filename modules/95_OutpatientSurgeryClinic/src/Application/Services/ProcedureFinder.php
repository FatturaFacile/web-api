<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Services;

use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Loads a procedure of the active company (the tenant scope keeps other companies out).
 */
final class ProcedureFinder
{
    /**
     * @throws ClinicException procedure_not_found
     */
    public function find(string $id, bool $lock = false): SurgicalProcedure
    {
        $query = SurgicalProcedure::query();

        if ($lock) {
            $query->lockForUpdate();
        }

        $procedure = $query->find($id);

        if ($procedure === null) {
            throw ClinicException::because('procedure_not_found', [], 404);
        }

        return $procedure;
    }
}
