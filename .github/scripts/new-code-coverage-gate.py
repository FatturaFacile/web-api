#!/usr/bin/env python3
"""Line and branch coverage gate over the lines a change adds under src/.

The other coverage gates are totals of whole layers, where a small untested change disappears. This one counts only the
added lines, over the union of the coverlet JSON reports. The EF Core migrations are generated and left out.

Usage: new-code-coverage-gate.py <threshold> <base commit> <report> [<report> ...]
Exit code: 0 when both totals reach the threshold (or there is no base to compare with), 1 when one is below it, 2 when
a report is missing or the base cannot be read.
"""
import importlib
import os
import re
import subprocess
import sys

# The report reader of the Application and Domain gate, next to this file.
load = importlib.import_module("coverage-gate").load

HUNK = re.compile(r"^@@ -\S+ \+(\d+)(?:,(\d+))? @@")


def added_lines(base):
    """Returns {repository path: {added line numbers}} of the C# files under src/."""
    command = ["git", "diff", "--unified=0", "--no-color", "--no-ext-diff", f"{base}...HEAD", "--",
               "src/*.cs", ":(exclude,glob)src/**/Migrations/**"]
    diff = subprocess.run(command, check=True, capture_output=True, text=True, encoding="utf-8").stdout
    files, current = {}, None
    for line in diff.splitlines():
        if line.startswith("+++ "):
            current = line[6:] if line.startswith("+++ b/") else None
        elif current and (hunk := HUNK.match(line)):
            start, count = int(hunk[1]), int(hunk[2] or 1)
            files.setdefault(current, set()).update(range(start, start + count))
    return files


def measure(changed, reports):
    """Returns ({(file, line): hit}, {(file, branch...): hit}) of the added lines that any report instrumented."""
    lines, branches = {}, {}
    for report in reports:
        for file, (found_lines, found_branches) in load(report).items():
            path = "/" + file.replace("\\", "/").lstrip("/")
            source = next((name for name in changed if path.endswith("/" + name)), None)
            if source is None:
                continue
            for number, hit in found_lines.items():
                if int(number) in changed[source]:
                    lines[source, int(number)] = lines.get((source, int(number)), False) or hit
            for branch, hit in found_branches.items():
                if branch[2] in changed[source]:
                    branches[(source, *branch)] = branches.get((source, *branch), False) or hit
    return lines, branches


def main(arguments):
    if len(arguments) < 3 or not all(os.path.isfile(path) for path in arguments[2:]):
        print(f"::error::New code coverage gate: a report is missing ({' '.join(arguments[2:]) or 'none given'})")
        return 2
    threshold, base = float(arguments[0]), arguments[1]
    if not base.strip("0"):
        print("::notice::New code coverage gate: this run has no base commit to compare with")
        return 0
    try:
        changed = added_lines(base)
    except subprocess.CalledProcessError as failure:
        print(f"::error::New code coverage gate: cannot compare with {base}: {failure.stderr.strip()}")
        return 2

    lines, branches = measure(changed, arguments[2:])
    percentages = {}
    for name, hits in (("line", lines), ("branch", branches)):
        covered = sum(hits.values())
        percentages[name] = 100.0 * covered / len(hits) if hits else 100.0
        print(f"new code {name} coverage: {percentages[name]:.2f}% ({covered}/{len(hits)})")
    missed = sorted({key[0] for key, hit in [*lines.items(), *branches.items()] if not hit})
    for name in missed:
        numbers = sorted(number for (file, number), hit in lines.items() if file == name and not hit)
        print(f"  not fully covered: {name} {numbers[:20]}")

    passed = all(value >= threshold for value in percentages.values())
    summary = os.environ.get("GITHUB_STEP_SUMMARY")
    if summary:
        with open(summary, "a", encoding="utf-8") as handle:
            handle.write(f"\n### Coverage of the new code\n\n"
                         f"Line {percentages['line']:.2f}%, branch {percentages['branch']:.2f}% "
                         f"(threshold {threshold:g}%): {'passed' if passed else 'below the threshold'}\n")
    return 0 if passed else 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
