<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

enum AttachmentKind: string
{
    case Attachment = 'attachment';
    case Inline = 'inline';
    case Envelope = 'envelope';
}
