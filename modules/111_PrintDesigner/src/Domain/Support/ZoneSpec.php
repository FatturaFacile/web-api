<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Support;

use Modules\PrintDesigner\Domain\Enums\ZoneType;

/**
 * A protected regulatory zone of a template as the compliance strategies and the render engine see it.
 */
final readonly class ZoneSpec
{
    public function __construct(
        public ZoneType $type,
        public string $enforcedFont = 'Liberation Sans',
        public bool $perforationScissorsLine = true,
        public bool $locked = true,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        $type = ZoneType::from((string) $data['zone_type']);

        return new self(
            $type,
            (string) ($data['enforced_font_family'] ?? $type->defaultFont()),
            (bool) ($data['perforation_scissors_line_enabled'] ?? true),
            (bool) ($data['is_locked'] ?? true),
        );
    }

    /**
     * @return array{width: float, height: float, anchor: string}
     */
    public function dimensions(): array
    {
        return $this->type->lockedDimensionsMm();
    }
}
