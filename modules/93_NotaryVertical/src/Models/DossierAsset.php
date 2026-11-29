<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\NotaryVertical\Domain\Enums\AssetType;

/**
 * Real estate (cadastral data in Italy, EGRID / Grundbuch folio in Switzerland) or company share a deed refers to.
 *
 * @property string $dossier_id
 * @property AssetType $asset_type
 * @property string|null $description
 * @property string|null $foglio
 * @property string|null $particella
 * @property string|null $subalterno
 * @property string|null $cadastral_category
 * @property string|null $cadastral_income
 * @property bool $is_appurtenance
 * @property string|null $egrid
 * @property string|null $grundbuch_folio
 * @property string|null $zefix_uid
 * @property string $declared_price
 * @property string $cadastral_value
 */
final class DossierAsset extends BaseEnterpriseModel
{
    protected $table = 'notary_dossier_assets';

    protected function casts(): array
    {
        return ['asset_type' => AssetType::class, 'is_appurtenance' => 'boolean', 'cadastral_income' => 'decimal:2', 'declared_price' => 'decimal:2', 'cadastral_value' => 'decimal:2'];
    }
}
