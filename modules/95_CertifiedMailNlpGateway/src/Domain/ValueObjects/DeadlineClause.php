<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\ValueObjects;

use Modules\CertifiedMailNlpGateway\Domain\Enums\Jurisdiction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\OffsetUnit;

/**
 * A term found in an act: written in the text (`explicit`) or the statutory term of the kind of act (`rule_code` names the provision).
 */
final readonly class DeadlineClause
{
    public function __construct(
        public string $excerpt,
        public ?int $value,
        public OffsetUnit $unit,
        public string $ruleCode,
        public Jurisdiction $jurisdiction,
        public bool $immediate = false,
        public bool $explicit = true,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'excerpt' => $this->excerpt, 'value' => $this->value, 'unit' => $this->unit->value, 'rule_code' => $this->ruleCode,
            'jurisdiction' => $this->jurisdiction->value, 'immediate' => $this->immediate, 'explicit' => $this->explicit,
        ];
    }
}
