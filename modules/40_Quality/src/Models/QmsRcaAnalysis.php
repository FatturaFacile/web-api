<?php

declare(strict_types=1);

namespace Modules\Quality\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A structured root cause analysis of a non-conformity: 5 Whys, Ishikawa (6M fishbone) or 8D report. The method
 * specific structure lives in `content` and is validated by RcaContentValidator.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $nonconformity_id
 * @property string $method
 * @property string $problem_statement
 * @property string|null $root_cause
 * @property string|null $verification_notes
 * @property array<string, mixed> $content
 * @property string $status
 * @property string|null $created_by
 * @property Carbon|null $concluded_at
 */
final class QmsRcaAnalysis extends BaseEnterpriseModel
{
    public const string FiveWhys = 'five_whys';

    public const string Ishikawa = 'ishikawa';

    public const string EightD = 'eight_d';

    public const array Methods = [self::FiveWhys, self::Ishikawa, self::EightD];

    /** The six standard Ishikawa categories (6M). */
    public const array IshikawaCategories = ['man', 'machine', 'method', 'material', 'measurement', 'environment'];

    /** The eight disciplines of an 8D report. */
    public const array Disciplines = ['d1', 'd2', 'd3', 'd4', 'd5', 'd6', 'd7', 'd8'];

    protected $table = 'qms_rca_analyses';

    protected function casts(): array
    {
        return [
            'content' => 'array',
            'concluded_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<QmsNonconformity, $this>
     */
    public function nonconformity(): BelongsTo
    {
        return $this->belongsTo(QmsNonconformity::class, 'nonconformity_id');
    }
}
