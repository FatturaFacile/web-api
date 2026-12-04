<?php

declare(strict_types=1);

namespace Modules\Associations\Enums;

/**
 * Kind of a fund of the association: free, restricted by a third party or designated by the board.
 */
enum FundType: string
{
    case Unrestricted = 'unrestricted';
    case TemporarilyRestricted = 'temporarily_restricted';
    case BoardDesignated = 'board_designated';
}
