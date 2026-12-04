<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * A qualification questionnaire. The default one is global (visible to every company); a company can define its own.
 *
 * @property string $code
 * @property int $version
 * @property string $title_key
 * @property bool $is_active
 */
final class EsgQuestionnaire extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'supplier_esg_questionnaires';

    protected function casts(): array
    {
        return ['is_active' => 'boolean', 'version' => 'integer'];
    }

    /**
     * @return HasMany<EsgQuestion, $this>
     */
    public function questions(): HasMany
    {
        return $this->hasMany(EsgQuestion::class, 'questionnaire_id')->orderBy('sort_order');
    }
}
