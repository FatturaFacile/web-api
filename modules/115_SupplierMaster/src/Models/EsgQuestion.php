<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\SupplierMaster\Domain\Enums\EsgPillar;
use Modules\SupplierMaster\Domain\Enums\QuestionType;

/**
 * A weighted question of a questionnaire. Choice options carry their score (0-100), numeric questions the range the
 * answer is scored on.
 *
 * @property string $questionnaire_id
 * @property string $code
 * @property EsgPillar $pillar
 * @property QuestionType $question_type
 * @property string $weight
 * @property bool $is_required
 * @property bool $requires_evidence
 * @property list<array{value: string, score: int|float}>|null $options
 * @property array{min: int|float, max: int|float, higher_is_better?: bool}|null $numeric_rules
 * @property string $label_key
 */
final class EsgQuestion extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'supplier_esg_questions';

    protected function casts(): array
    {
        return [
            'pillar' => EsgPillar::class,
            'question_type' => QuestionType::class,
            'weight' => 'decimal:2',
            'is_required' => 'boolean',
            'requires_evidence' => 'boolean',
            'options' => 'array',
            'numeric_rules' => 'array',
            'sort_order' => 'integer',
        ];
    }
}
