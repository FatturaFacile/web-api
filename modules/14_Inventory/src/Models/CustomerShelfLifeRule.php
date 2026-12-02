<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Inventory\Enums\ShelfLifeEnforcementMode;
use Modules\Inventory\Enums\ShelfLifeReferenceDate;

/**
 * A minimum residual shelf life agreed with a customer or a sales channel (e.g. retail chains accepting goods only
 * with at least 70% of their life left). The scope columns decide how specific the rule is; see ShelfLifeRuleResolver.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $customer_id
 * @property string|null $sales_channel
 * @property string|null $stock_item_id
 * @property string|null $stock_item_category_id
 * @property int|null $min_residual_days
 * @property string|null $min_residual_percent
 * @property string $enforcement_mode
 * @property string $reference_date_type
 * @property int $priority
 * @property bool $is_active
 * @property string|null $notes
 */
final class CustomerShelfLifeRule extends BaseEnterpriseModel
{
    protected $table = 'customer_shelf_life_rules';

    protected function casts(): array
    {
        return [
            'min_residual_days' => 'integer',
            'min_residual_percent' => 'decimal:2',
            'priority' => 'integer',
            'is_active' => 'boolean',
        ];
    }

    public function enforcement(): ShelfLifeEnforcementMode
    {
        return ShelfLifeEnforcementMode::tryFrom((string) $this->enforcement_mode) ?? ShelfLifeEnforcementMode::WarnWithOverride;
    }

    public function referenceDateType(): ShelfLifeReferenceDate
    {
        return ShelfLifeReferenceDate::tryFrom((string) $this->reference_date_type) ?? ShelfLifeReferenceDate::ShipmentDate;
    }

    /**
     * Specificity tier, lower is more specific: customer + item, customer + category, customer, channel + item,
     * channel + category, channel.
     */
    public function tier(): int
    {
        $hasItem = $this->stock_item_id !== null;
        $hasCategory = $this->stock_item_category_id !== null;

        if ($this->customer_id !== null) {
            return $hasItem ? 1 : ($hasCategory ? 2 : 3);
        }

        return $hasItem ? 4 : ($hasCategory ? 5 : 6);
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<StockItemCategory, $this>
     */
    public function category(): BelongsTo
    {
        return $this->belongsTo(StockItemCategory::class, 'stock_item_category_id');
    }
}
