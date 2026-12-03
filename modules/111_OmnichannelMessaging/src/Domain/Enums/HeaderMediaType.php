<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Enums;

enum HeaderMediaType: string
{
    case None = 'none';
    case DocumentPdf = 'document_pdf';
    case Image = 'image';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
