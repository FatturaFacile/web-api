<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Domain\Enums;

enum OAuthPurpose: string
{
    /** An administrator connects the workspace of the company. */
    case Workspace = 'workspace';

    /** A user links the personal account (chat identity, calendar access). */
    case Identity = 'identity';
}
