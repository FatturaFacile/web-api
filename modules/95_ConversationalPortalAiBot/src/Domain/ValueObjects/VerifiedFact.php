<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\ValueObjects;

use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;

/**
 * A figure or status taken from the transactional database by a tool during the conversation. The output guardrail accepts a number in an answer only when
 * a verified fact of the same kind carries it.
 */
final readonly class VerifiedFact
{
    public function __construct(
        public FactKind $kind,
        public float|string $value,
        public string $label = '',
        public ?string $family = null,
    ) {}

    /**
     * @return array{kind: string, value: float|string, label: string, family: string|null}
     */
    public function toArray(): array
    {
        return ['kind' => $this->kind->value, 'value' => $this->value, 'label' => $this->label, 'family' => $this->family];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        $kind = FactKind::from((string) ($data['kind'] ?? 'reference'));
        $value = $data['value'] ?? '';

        return new self(
            $kind,
            in_array($kind, [FactKind::Money, FactKind::Percent, FactKind::Quantity], true) ? (float) $value : (string) $value,
            (string) ($data['label'] ?? ''),
            isset($data['family']) ? (string) $data['family'] : null,
        );
    }
}
