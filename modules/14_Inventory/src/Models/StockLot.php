<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use App\Models\Contact;
use App\Models\Product;
use App\Models\User;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Inventory\Enums\LotComplianceStatus;

/**
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $company_id
 * @property string $stock_item_id
 * @property string|null $product_id
 * @property string $lot_number
 * @property string|null $supplier_lot_number
 * @property string|null $supplier_id
 * @property Carbon|null $manufacturing_date
 * @property Carbon|null $production_date
 * @property Carbon|null $expiration_date
 * @property Carbon|null $best_before_date
 * @property Carbon|null $removal_alert_date
 * @property string|null $serial_or_sscc
 * @property Carbon|null $quarantined_at
 * @property string|null $quarantine_reason
 * @property string|null $quarantine_location_id
 * @property string|null $last_alert_stage
 * @property bool $is_quarantined
 * @property string $compliance_status
 * @property string|null $block_reason
 * @property Carbon|null $blocked_at
 * @property string|null $blocked_by
 * @property string|null $notes
 * @property string|null $lot_level
 * @property Carbon|null $received_at
 * @property string|null $certification_scheme
 * @property string|null $certification_reference
 * @property Carbon|null $certification_date
 * @property string|null $coa_document_path
 * @property string|null $coa_reference
 * @property string|null $coa_original_name
 * @property string|null $coa_mime_type
 * @property int|null $coa_size
 * @property string|null $coa_disk
 */
final class StockLot extends BaseEnterpriseModel
{
    protected $table = 'stock_lots';

    protected function casts(): array
    {
        return [
            'manufacturing_date' => 'date',
            'production_date' => 'date',
            'expiration_date' => 'date',
            'best_before_date' => 'date',
            'removal_alert_date' => 'date',
            'quarantined_at' => 'datetime',
            'is_quarantined' => 'boolean',
            'received_at' => 'date',
            'certification_date' => 'date',
            'blocked_at' => 'datetime',
            'coa_size' => 'integer',
        ];
    }

    protected static function booted(): void
    {
        self::saving(static function (self $lot): void {
            if ($lot->production_date !== null && $lot->manufacturing_date === null) {
                $lot->manufacturing_date = $lot->production_date;
            } elseif ($lot->manufacturing_date !== null && $lot->production_date === null) {
                $lot->production_date = $lot->manufacturing_date;
            }

            if ($lot->product_id === null && $lot->stock_item_id !== '') {
                $productId = StockItem::query()
                    ->where('id', $lot->stock_item_id)
                    ->value('product_id');
                if (is_string($productId) && $productId !== '') {
                    $lot->product_id = $productId;
                }
            }

            if ($lot->isDirty('compliance_status')) {
                $status = (string) ($lot->compliance_status ?: LotComplianceStatus::Released->value);
                $lot->is_quarantined = in_array($status, LotComplianceStatus::restrictedValues(), true);
            } elseif ($lot->isDirty('is_quarantined')) {
                $lot->compliance_status = $lot->is_quarantined
                    ? LotComplianceStatus::Quarantine->value
                    : LotComplianceStatus::Released->value;
            } elseif (! $lot->compliance_status) {
                $lot->compliance_status = $lot->is_quarantined
                    ? LotComplianceStatus::Quarantine->value
                    : LotComplianceStatus::Released->value;
            }
        });
    }

    public function effectiveComplianceStatus(): string
    {
        $status = (string) ($this->compliance_status ?: ($this->is_quarantined ? LotComplianceStatus::Quarantine->value : LotComplianceStatus::Released->value));

        if ($status === LotComplianceStatus::Released->value && $this->expiration_date !== null && $this->expiration_date->lt(today())) {
            return LotComplianceStatus::Expired->value;
        }

        return $status;
    }

    public function isRestricted(): bool
    {
        if ($this->is_quarantined) {
            return true;
        }

        return in_array($this->effectiveComplianceStatus(), LotComplianceStatus::restrictedValues(), true);
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<Product, $this>
     */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'supplier_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function blockedByUser(): BelongsTo
    {
        return $this->belongsTo(User::class, 'blocked_by');
    }

    /**
     * @return HasMany<StockQuant, $this>
     */
    public function quants(): HasMany
    {
        return $this->hasMany(StockQuant::class, 'lot_id');
    }

    /**
     * The links to the lots this one was made from.
     *
     * @return HasMany<StockLotLink, $this>
     */
    public function componentLinks(): HasMany
    {
        return $this->hasMany(StockLotLink::class, 'lot_id');
    }

    /**
     * The links to the lots made from this one.
     *
     * @return HasMany<StockLotLink, $this>
     */
    public function derivedLinks(): HasMany
    {
        return $this->hasMany(StockLotLink::class, 'component_lot_id');
    }

    /**
     * @return HasMany<StockTraceabilityLink, $this>
     */
    public function traceabilityParentLinks(): HasMany
    {
        return $this->hasMany(StockTraceabilityLink::class, 'child_lot_id');
    }

    /**
     * @return HasMany<StockTraceabilityLink, $this>
     */
    public function traceabilityChildLinks(): HasMany
    {
        return $this->hasMany(StockTraceabilityLink::class, 'parent_lot_id');
    }

    /**
     * @return HasMany<StockSerialNumber, $this>
     */
    public function serialNumbers(): HasMany
    {
        return $this->hasMany(StockSerialNumber::class, 'lot_id');
    }
}
