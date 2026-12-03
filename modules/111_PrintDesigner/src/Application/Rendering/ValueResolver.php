<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Modules\PrintDesigner\Domain\Support\BindingText;

/**
 * Reads the value of a data path and formats it for the recipient: shared by the PDF, ZPL and ESC/POS renderers.
 */
final class ValueResolver
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function raw(string $path, array $data): mixed
    {
        $current = $data;

        foreach (explode('.', $path) as $segment) {
            if (! is_array($current) || ! array_key_exists($segment, $current)) {
                return null;
            }

            $current = $current[$segment];
        }

        return $current;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function formatted(string $path, array $data, RenderContext $context): string
    {
        return $context->formatter->apply($this->raw($path, $data), $context->fieldFormats[$path] ?? [], $context->document->currency);
    }

    /**
     * Replaces every `{{path}}` of a text with its formatted value.
     *
     * @param  array<string, mixed>  $data
     */
    public function interpolate(string $text, array $data, RenderContext $context): string
    {
        return BindingText::replace($text, fn (string $path): string => $this->formatted($path, $data, $context));
    }

    /**
     * The value of a `field` element: its own format, else the format of the path.
     *
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     */
    public function field(array $element, array $data, RenderContext $context): string
    {
        $path = BindingText::strip((string) ($element['binding'] ?? ''));

        if ($path === '') {
            return '';
        }

        $format = is_array($element['format'] ?? null) ? $element['format'] : ($context->fieldFormats[$path] ?? []);

        return $context->formatter->apply($this->raw($path, $data), $format, $context->document->currency);
    }
}
