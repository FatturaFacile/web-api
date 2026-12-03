<?php

declare(strict_types=1);

namespace Modules\Plm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Manufacturing\Models\MfgItem;

/**
 * A technical document of the vault (drawing, datasheet, certificate, work instruction...) of an item, optionally
 * bound to one revision of the item. Its files are the immutable versions; the status tells whether the current
 * version is approved for use.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $mfg_item_id
 * @property string|null $revision_id
 * @property string $code
 * @property string $title
 * @property string $category
 * @property string $status
 * @property string|null $description
 * @property int $current_version
 * @property string|null $created_by
 * @property string|null $decided_by
 * @property Carbon|null $decided_at
 * @property string|null $decision_comment
 * @property list<array<string, mixed>>|null $audit_trail_json
 */
final class PlmDocument extends BaseEnterpriseModel
{
    public const string Draft = 'draft';

    public const string InReview = 'in_review';

    public const string Approved = 'approved';

    public const string Obsolete = 'obsolete';

    /** @var list<string> */
    public const array Statuses = [self::Draft, self::InReview, self::Approved, self::Obsolete];

    /** @var list<string> */
    public const array Categories = ['drawing', 'cad_model', 'datasheet', 'certificate', 'work_instruction', 'specification', 'test_report', 'other'];

    /** @var list<string> */
    public const array Extensions = ['pdf', 'dwg', 'dxf', 'step', 'stp', 'stl', 'iges', 'igs', 'png', 'jpg', 'jpeg', 'svg', 'tif', 'tiff', 'doc', 'docx', 'xls', 'xlsx', 'txt', 'csv', 'zip'];

    /** @var list<string> */
    public const array Previewable = ['pdf', 'png', 'jpg', 'jpeg', 'svg'];

    protected $table = 'plm_documents';

    protected function casts(): array
    {
        return [
            'current_version' => 'integer',
            'decided_at' => 'datetime',
            'audit_trail_json' => 'array',
        ];
    }

    /**
     * @return BelongsTo<MfgItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(MfgItem::class, 'mfg_item_id');
    }

    /**
     * @return BelongsTo<PlmItemRevision, $this>
     */
    public function revision(): BelongsTo
    {
        return $this->belongsTo(PlmItemRevision::class, 'revision_id');
    }

    /**
     * @return HasMany<PlmDocumentVersion, $this>
     */
    public function versions(): HasMany
    {
        return $this->hasMany(PlmDocumentVersion::class, 'document_id')->orderByDesc('version');
    }
}
