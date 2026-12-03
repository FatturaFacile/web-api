<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Illuminate\Support\Facades\Lang;

/**
 * Texts the engine prints itself (carry-forward rows, page numbers, the payment part captions), always in the language of the recipient.
 */
final readonly class RenderLabels
{
    public function __construct(public string $language) {}

    /**
     * @param  array<string, scalar>  $replace
     */
    public function get(string $key, array $replace = []): string
    {
        return (string) Lang::get('print_designer.render.'.$key, $replace, $this->language);
    }

    /**
     * Caption of a payment part field (`account`, `reference`, ...).
     */
    public function qr(string $key): string
    {
        return (string) Lang::get('print_designer.qr_bill.'.$key, [], $this->language);
    }

    /** `PRINTD.COL.unit_price` becomes the caption of the column in the recipient's language. */
    public function column(string $labelKey): string
    {
        $key = strtolower((string) preg_replace('/^PRINTD\.COL\./', '', $labelKey));
        $path = 'print_designer.columns.'.$key;

        return Lang::has($path, $this->language) ? (string) Lang::get($path, [], $this->language) : $key;
    }
}
