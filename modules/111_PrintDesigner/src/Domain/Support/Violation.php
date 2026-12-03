<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Support;

/**
 * A rule a layout breaks. The code is stable and translated by the client (`PRINTD.VIOLATION.<code>`) and by the API (lang `print_designer.violations.<code>`).
 * Positions are millimetres from the top-left corner of the page.
 */
final readonly class Violation
{
    public const string ERROR = 'error';

    public const string WARNING = 'warning';

    /**
     * @param  array<string, scalar|null>  $params
     */
    public function __construct(
        public string $code,
        public string $severity = self::ERROR,
        public array $params = [],
        public ?string $elementId = null,
        public ?string $zone = null,
        public ?float $x = null,
        public ?float $y = null,
        public ?float $width = null,
        public ?float $height = null,
        public ?float $bottom = null,
        public ?float $limit = null,
    ) {}

    /**
     * @param  array<string, scalar|null>  $params
     */
    public static function error(string $code, array $params = [], ?string $elementId = null, ?string $zone = null): self
    {
        return new self($code, self::ERROR, $params, $elementId, $zone);
    }

    /**
     * @param  array<string, scalar|null>  $params
     */
    public static function warning(string $code, array $params = [], ?string $elementId = null, ?string $zone = null): self
    {
        return new self($code, self::WARNING, $params, $elementId, $zone);
    }

    /** The same violation located on the page. */
    public function at(float $x, float $y, float $width, float $height, ?float $limit = null): self
    {
        $bottom = round($y + $height, 2);
        $params = $this->params + ['x' => round($x, 2), 'y' => round($y, 2), 'width' => round($width, 2), 'height' => round($height, 2), 'bottom' => $bottom]
            + ($limit === null ? [] : ['limit' => round($limit, 2)]);

        return new self(
            $this->code, $this->severity, $params, $this->elementId, $this->zone,
            round($x, 2), round($y, 2), round($width, 2), round($height, 2), $bottom, $limit === null ? null : round($limit, 2),
        );
    }

    public function isError(): bool
    {
        return $this->severity === self::ERROR;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return array_filter([
            'code' => $this->code,
            'severity' => $this->severity,
            'message_key' => 'PRINTD.VIOLATION.'.$this->code,
            'params' => $this->params,
            'element_id' => $this->elementId,
            'zone' => $this->zone,
            'x' => $this->x,
            'y' => $this->y,
            'width' => $this->width,
            'height' => $this->height,
            'bottom' => $this->bottom,
            'limit' => $this->limit,
        ], static fn (mixed $value): bool => $value !== null);
    }
}
