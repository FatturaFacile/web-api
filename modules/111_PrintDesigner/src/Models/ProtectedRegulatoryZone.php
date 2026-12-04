<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Support\ZoneSpec;

/**
 * A regulatory area of the page that the designer locks (Swiss QR-bill payment part, Italian courtesy footer).
 *
 * @property string $template_id
 * @property ZoneType $zone_type
 * @property array{width: float, height: float, anchor: string} $locked_dimensions_mm
 * @property string $enforced_font_family
 * @property bool $perforation_scissors_line_enabled
 * @property bool $is_locked
 */
final class ProtectedRegulatoryZone extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'protected_regulatory_zones';

    protected function casts(): array
    {
        return [
            'zone_type' => ZoneType::class,
            'locked_dimensions_mm' => 'array',
            'perforation_scissors_line_enabled' => 'boolean',
            'is_locked' => 'boolean',
        ];
    }

    /** @return BelongsTo<PrintDocumentTemplate, $this> */
    public function template(): BelongsTo
    {
        return $this->belongsTo(PrintDocumentTemplate::class, 'template_id');
    }

    public function toSpec(): ZoneSpec
    {
        return new ZoneSpec($this->zone_type, $this->enforced_font_family, $this->perforation_scissors_line_enabled, $this->is_locked);
    }
}
