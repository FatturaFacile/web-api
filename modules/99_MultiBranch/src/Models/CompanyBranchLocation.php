<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\MultiBranch\Domain\Enums\BranchType;

/**
 * A branch / local unit of the company: head office (sede legale), registered branch (succursale ZEFIX / unità locale REA), shop or warehouse hub.
 *
 * @property string $branch_code
 * @property string $name
 * @property BranchType $branch_type
 * @property string|null $bur_ree_establishment_id
 * @property string|null $zefix_branch_uid
 * @property string|null $canton_code
 * @property string $default_language
 * @property string|null $qr_iban
 * @property string|null $bank_account_id
 * @property string|null $rea_office_province
 * @property string|null $rea_local_unit_number
 * @property string|null $separate_vat_activity_art36_id
 * @property string|null $default_warehouse_id
 * @property string|null $default_bank_account_id
 * @property string|null $default_geo_price_list_id
 * @property string|null $address_street
 * @property string|null $address_city
 * @property string|null $address_postal_code
 * @property string $address_country
 * @property string|null $letterhead_header_html
 * @property string|null $letterhead_footer_html
 * @property string|null $logo_media_id
 * @property bool $is_active
 * @property bool $is_headquarters
 * @property string|null $created_by
 */
final class CompanyBranchLocation extends BaseEnterpriseModel
{
    protected $table = 'company_branch_locations';

    protected function casts(): array
    {
        return [
            'branch_type' => BranchType::class,
            'is_active' => 'boolean',
            'is_headquarters' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<SeparateVatActivityArt36, $this>
     */
    public function vatActivity(): BelongsTo
    {
        return $this->belongsTo(SeparateVatActivityArt36::class, 'separate_vat_activity_art36_id');
    }

    /**
     * @return HasMany<SectionalDocumentSequence, $this>
     */
    public function sequences(): HasMany
    {
        return $this->hasMany(SectionalDocumentSequence::class, 'branch_id');
    }

    /**
     * @return HasMany<UserBranchAssignment, $this>
     */
    public function assignments(): HasMany
    {
        return $this->hasMany(UserBranchAssignment::class, 'branch_id');
    }
}
