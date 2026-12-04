<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;

/**
 * Safety checklist template (LOTO lockout or statutory inspection) of a jurisdiction. Global rows (no tenant) are the SUVA / EKAS and D.Lgs. 81/08 defaults;
 * the title is EAM.TPL.<code>.TITLE and the step n is EAM.TPL.<code>.S<n> in the translation store.
 *
 * @property string $code
 * @property Jurisdiction $jurisdiction
 * @property string $kind loto|inspection
 * @property int $steps_count
 * @property bool $is_active
 */
final class EamChecklistTemplate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'ieam_checklist_templates';

    protected function casts(): array
    {
        return ['jurisdiction' => Jurisdiction::class, 'steps_count' => 'integer', 'is_active' => 'boolean'];
    }
}
