<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\ValueObjects;

/**
 * The outcome of checking a candidate text against the placeholders of the system text.
 *
 * @phpstan-type PlaceholderError array{code: string, placeholder: string|null}
 */
final readonly class PlaceholderValidationResult
{
    /**
     * @param  list<PlaceholderError>  $errors
     * @param  list<string>  $required  the placeholders the candidate must keep, as written in the system text
     */
    public function __construct(public array $errors, public array $required) {}

    public function isValid(): bool
    {
        return $this->errors === [];
    }

    /**
     * @return list<string>
     */
    public function codes(): array
    {
        return array_values(array_unique(array_map(static fn (array $error): string => $error['code'], $this->errors)));
    }

    /**
     * @return list<PlaceholderError>
     */
    public function errors(): array
    {
        return $this->errors;
    }
}
