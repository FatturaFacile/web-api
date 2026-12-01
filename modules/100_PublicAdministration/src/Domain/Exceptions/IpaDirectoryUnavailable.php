<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Exceptions;

use RuntimeException;

/**
 * The IPA open data service could not be reached or answered with an error: the registry cannot be consulted now.
 */
final class IpaDirectoryUnavailable extends RuntimeException {}
