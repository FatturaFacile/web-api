<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\EyewearManufacturing\Domain\Enums\FrameMaterial;
use Modules\EyewearManufacturing\Domain\Enums\RegulatoryClass;

/**
 * Collection model of the house: the base article with its regulatory classification, material, UDI references, origin and laser marking templates.
 *
 * @property string|null $product_id
 * @property string $code
 * @property string $name
 * @property string $brand
 * @property string|null $collection
 * @property RegulatoryClass $regulatory_class
 * @property FrameMaterial $material
 * @property string|null $basic_udi_di
 * @property string|null $eudamed_reference
 * @property string|null $iso_standard
 * @property string $country_of_origin
 * @property string|null $laser_template_left
 * @property string|null $laser_template_right
 * @property bool $is_active
 * @property string|null $notes
 * @property string|null $created_by
 */
final class CollectionModel extends BaseEnterpriseModel
{
    protected $table = 'eyewear_collection_models';

    protected function casts(): array
    {
        return [
            'regulatory_class' => RegulatoryClass::class,
            'material' => FrameMaterial::class,
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<Caliber, $this>
     */
    public function calibers(): HasMany
    {
        return $this->hasMany(Caliber::class, 'model_id');
    }

    /**
     * @return HasMany<Colorway, $this>
     */
    public function colorways(): HasMany
    {
        return $this->hasMany(Colorway::class, 'model_id');
    }

    /**
     * @return HasMany<Variant, $this>
     */
    public function variants(): HasMany
    {
        return $this->hasMany(Variant::class, 'model_id');
    }

    /**
     * @return HasMany<BomRule, $this>
     */
    public function bomRules(): HasMany
    {
        return $this->hasMany(BomRule::class, 'model_id');
    }
}
