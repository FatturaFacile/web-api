<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\SupplierPortal\Enums\Criticality;

/**
 * A type of document the company requires from its suppliers (DURC, chamber of commerce extract, insurance, Swiss UID
 * extract, ISO certificates...), optionally for the suppliers of one country only.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $code
 * @property string $name
 * @property string|null $country
 * @property bool $is_mandatory
 * @property bool $requires_expiry
 * @property int|null $validity_days
 * @property int $alert_days
 * @property bool $is_active
 * @property int $sort_order
 * @property string $criticality BLOCKING or WARNING
 * @property string|null $supplier_category_id
 * @property string|null $legal_reference
 * @property string|null $issuing_authority
 * @property list<int>|null $alert_thresholds
 * @property string|null $name_key
 * @property string|null $description_key
 */
final class DocumentRequirement extends BaseEnterpriseModel
{
    /**
     * Days before the expiry at which the alerts are sent when the requirement has no steps of its own; the day of the
     * expiry (0) is always added.
     *
     * @var list<int>
     */
    public const array DefaultAlertThresholds = [30, 15, 7];

    protected $table = 'sp_document_requirements';

    protected function casts(): array
    {
        return [
            'is_mandatory' => 'boolean',
            'requires_expiry' => 'boolean',
            'validity_days' => 'integer',
            'alert_days' => 'integer',
            'is_active' => 'boolean',
            'sort_order' => 'integer',
            'alert_thresholds' => 'array',
        ];
    }

    public function isBlocking(): bool
    {
        return (string) $this->criticality === Criticality::Blocking->value;
    }

    /**
     * Alert steps in days before the expiry, from the farthest to the day of the expiry (0). With no steps of its own the
     * requirement uses 30, 15 and 7 days plus its alert_days, which keeps the requirements created before the steps
     * existed working.
     *
     * @return list<int>
     */
    public function effectiveAlertSteps(): array
    {
        $steps = is_array($this->alert_thresholds) && $this->alert_thresholds !== []
            ? array_map('intval', $this->alert_thresholds)
            : [...self::DefaultAlertThresholds, (int) $this->alert_days, (int) config('supplier_portal.final_alert_days')];

        $steps = array_values(array_unique(array_filter($steps, static fn (int $step): bool => $step > 0)));
        rsort($steps);

        return [...$steps, 0];
    }

    /**
     * @return HasMany<SupplierDocumentSubmission, $this>
     */
    public function submissions(): HasMany
    {
        return $this->hasMany(SupplierDocumentSubmission::class, 'requirement_id');
    }
}
